using System;

namespace ILS.Accounts.DomainModel.Extensions;

public static class GuidExtensions
{
    /// <summary>
    /// Returns true if the value is Guid.Empty.
    /// </summary>
    public static bool IsEmpty(this Guid self)
    {
        return Guid.Empty.Equals(self);
    }
}
