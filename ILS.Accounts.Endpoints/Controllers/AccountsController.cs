using ILS.Accounts.DomainModel;
using ILS.Accounts.DomainModel.Contracts.Services;
using ILS.Accounts.DomainModel.Extensions;
using ILS.Accounts.Endpoints.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ILS.Accounts.Endpoints.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AccountsController : ControllerBase
{
    private readonly IAccountsService _service;

    public AccountsController(IAccountsService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<string>> Get()
    {
        return new[] { "value1", "value2" };
    }
}
