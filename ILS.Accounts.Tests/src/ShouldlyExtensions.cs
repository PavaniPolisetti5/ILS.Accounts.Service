using Shouldly;
using System;
using System.Linq;
using System.Reflection;

namespace ILS.Accounts.Tests;

public static class ShouldlyExtensions
{
    private static readonly Type[] SimpleTypes = {
        typeof(string),
        typeof(decimal),
        typeof(DateTime),
        typeof(DateTimeOffset),
        typeof(TimeSpan),
        typeof(Guid)
    };

    /// <summary>
    /// Compares all properties for equality. All property types must be simple.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="self"></param>
    /// <param name="expected"></param>
    /// <param name="ignoredProperties">Names of properties to be ignored.</param>
    public static void ShouldBeEquivalentTo<T>(this T self, T expected, params string[] ignoredProperties)
    where T : class
    {
        var props = self.GetType()
            .GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);

        foreach (var prop in props)
        {
            if (ignoredProperties.Contains(prop.Name))
                continue;
            if (!prop.PropertyType.IsSimpleType())
                throw new ArgumentException("All properties must be simple types.");
            var actual = prop.GetValue(self);
            var expectedValue = prop.GetValue(expected);
            actual.ShouldBe(expectedValue, $"Property name: {prop.Name}");
        }
    }

    private static bool IsSimpleType(this Type self)
    {
        return
            self.IsValueType ||
            self.IsPrimitive ||
            SimpleTypes.Contains(self) ||
            (Convert.GetTypeCode(self) != TypeCode.Object);
    }

}
