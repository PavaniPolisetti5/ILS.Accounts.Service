using ILS.Accounts.DomainModel.Extensions;
using Shouldly;
using System;
using Xunit;

namespace ILS.Accounts.Tests.DomainModel.Extensions;

public class GuidExtensionsTests
{
    [Fact]
    public void IsEmpty_ShouldReturnCorrectValue()
    {
        // Arrange
        var guid = Guid.NewGuid();

        // Act
        var actual = GuidExtensions.IsEmpty(guid);

        // Assert
        actual.ShouldBeFalse();
    }

    [Fact]
    public void IsEmpty_WithEmptyGuid_ShouldReturnTrue()
    {
        // Arrange
        var guid = Guid.Empty;

        // Act
        var actual = GuidExtensions.IsEmpty(guid);

        // Assert
        actual.ShouldBeTrue();
    }

}
