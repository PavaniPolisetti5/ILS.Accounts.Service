using ILS.Accounts.Endpoints.Extensions.DependencyInjection;
using ILS.Accounts.Repositories.Extensions.DependencyInjection;
using ILS.Accounts.Services.Extensions.DependencyInjection;
using ILS.Dapper.Extensions.DependencyInjection;
using ILS.Exceptions.Middleware.Extensions;
using ILS.HealthChecks;
using ILS.HealthChecks.DomainModel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Logging;
using System;
using System.Text.RegularExpressions;
using System.Diagnostics.CodeAnalysis;
using IConnectionFactory = ILS.Accounts.DomainModel.Contracts.Repositories.IConnectionFactory;
using Microsoft.OpenApi.Models;
using System.Collections.Generic;
using System.IO;

namespace ILS.Accounts.Endpoints;

//Excluded because the class is only partially unit testable
[ExcludeFromCodeCoverage]
public class Startup
{
    public class ConfigurationKeys
    {
        public const string IdentityAuthority = "Identity:Authority";
        public const string IdentityAudience = "Identity:Audience";
        public const string ServiceDependencies = "ServiceDependencies";
#if DEBUG
        // this one is read from an environment variable set in launchSettings.json
        public const string LaunchProfile = "LAUNCH_PROFILE";
#endif
    }
    public const string CorsPolicyName = "ILSPolicy";
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
    public void ConfigureServices(IServiceCollection services)
    {
#if DEBUG
        // This sets the title of the command window to show the Project Name along with the Process ID, so it's easier to see when running multiple services
        var assemblyName = System.Reflection.Assembly.GetEntryAssembly().GetName().Name;
        var processId = System.Diagnostics.Process.GetCurrentProcess().Id;
        Console.Title = $"{assemblyName} [Port: 6230] [PID: {processId}]";
        Console.WriteLine($"{assemblyName} Running on Machine: {Environment.MachineName.ToLower()}");
        Console.WriteLine($"{assemblyName} Process Id: {processId}\n");

        var launchProfile = Configuration[ConfigurationKeys.LaunchProfile];
        if ("MachineName".Equals(launchProfile, StringComparison.OrdinalIgnoreCase))
        {
            Configuration[ConfigurationKeys.IdentityAuthority] = $"http://{Environment.MachineName.ToLower()}.ilsdev.lan:5200";
            Configuration[ConfigurationKeys.IdentityAudience] = $"http://{Environment.MachineName.ToLower()}.ilsdev.lan:5200/resources";
            Console.WriteLine($"Identity audience: {Configuration[ConfigurationKeys.IdentityAudience]}");
        }

        // if not set to true, http exceptions during authn/authz will not include the relevant url
        IdentityModelEventSource.ShowPII = true;
#endif

        services.RegisterDataTypeHandlers();
        services.AddResponseCompression();
        services.AddMvc(options => options.EnableEndpointRouting = false);

        services.RegisterEndpoints()
                .RegisterServices()
                .RegisterRepository()
                .AddCors(options =>
                {
                    options.AddPolicy(CorsPolicyName, builder =>
                    {
                        builder
                            .SetIsOriginAllowed((origin) =>
                            {
                                var uri = new Uri(origin);
                                // allow any of the following host names:
                                // localhost
                                // [*.]ilsmart.com
                                // mkt-{name}-{one or more digits}.ilsdev.lan
                                var re = new Regex(@"^localhost$|^(?:.*\.?)ilsmart\.com$|^mkt-\w+-\d+\.ilsdev\.lan$|^(?:.*\.?)ilsmart\.com.mkt-\w+-\d+\.ilsdev\.lan$",
                                    RegexOptions.Compiled | RegexOptions.IgnoreCase);
                                return re.IsMatch(uri.Host);

                            })
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowCredentials();
                    });
                });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Base address of the identity server
                options.Authority = Configuration[ConfigurationKeys.IdentityAuthority];
                // Name of the API resource
                options.Audience = Configuration[ConfigurationKeys.IdentityAudience];
#if DEBUG
                options.RequireHttpsMetadata = false;
#endif
            });

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ILS Accounts Service",
                Version = "v1",
                Description = "Accounts"
            });

            // Add Bearer token security definition
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme."
            });

            // Add security requirement
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    new List<string>()
                }
            });

            var paths = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", System.IO.SearchOption.TopDirectoryOnly);
            foreach (var path in paths) c.IncludeXmlComments(path, includeControllerXmlComments: true);
        });


        var serviceDependencies = Configuration.GetSection(ConfigurationKeys.ServiceDependencies).Get<ServiceDependency[]>();

        services.AddHealthChecks()
            .AddServiceChecks(serviceDependencies)
            .AddOracleCheck<IConnectionFactory>();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseHsts()
               .UseCustomExceptionMiddleware("ILS.Accounts.Service");
        }

        app.UseStaticFiles();
        app.UsePathBase("accounts");
        app.UseSwagger(c => { c.RouteTemplate = "docs/{documentName}/doc.json"; });
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("accounts/docs/v1/doc.json", "ILS.Accounts.Service V1");
            c.RoutePrefix = "apidocs";

            if (env.IsProduction())
            {
                c.InjectStylesheet("/css/swagger-custom-production.css");
            }
        });

        app.UseCors(CorsPolicyName);
        app.UseAuthentication();
        app.UseResponseCompression();
        app.UseMvc();
        app.UseHealthChecks();
    }
}
