using System;
using System.Collections.Generic;
using System.Net;
using FizzWare.NBuilder;
using FizzWare.NBuilder.Generators;
using ILS.Accounts.DomainModel;
using Microsoft.AspNetCore.Mvc;
using Shouldly;
using ILS.Accounts.DomainModel.Contracts.Services;
using ILS.Accounts.Endpoints.Controllers;
using Xunit;
using Moq;
using System.Linq;

namespace ILS.Accounts.Tests.Endpoints.Controllers;

public class AccountsControllerTests
{
    public class MessageResult
    {
        public string Message { get; set; }
    }

}
