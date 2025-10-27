using ILS.Accounts.DomainModel;
using ILS.Accounts.DomainModel.Contracts.Services;
using Moq;
using System;
using System.Collections.Generic;

namespace ILS.Accounts.Tests;

public static class TypeFactory
{
    public static readonly ApplicationException DefaultException = new ApplicationException("AccountsService was called.");

}
