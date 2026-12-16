using FluentAssertions;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class SqlServerCountryDatabaseRouterTests
{
    [Theory]
    [InlineData("gb", "PostalCodes_GB")]
    [InlineData("US", "PostalCodes_US")]
    public void BuildsSafeCountryDatabaseNames(string iso, string expected)
    {
        SqlServerCountryDatabaseRouter.DatabaseNameForCountry(iso).Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("GB'; DROP DATABASE devdb;--")]
    [InlineData("ABC")]
    public void RejectsUnsafeCountryDatabaseNames(string iso)
    {
        var action = () => SqlServerCountryDatabaseRouter.DatabaseNameForCountry(iso);
        action.Should().Throw<ArgumentException>();
    }
}
