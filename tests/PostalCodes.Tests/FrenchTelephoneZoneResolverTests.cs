using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class FrenchTelephoneZoneResolverTests
{
    [Theory]
    [InlineData("11", "75", "1")]
    [InlineData("53", "35", "2")]
    [InlineData("04", "974", "2")]
    [InlineData("27", "39", "3")]
    [InlineData("84", "01", "4")]
    [InlineData("75", "33", "5")]
    [InlineData("03", "973", "5")]
    public void Resolve_MapsRegionalTelephoneZone(
        string regionCode,
        string departmentCode,
        string expected)
    {
        FrenchTelephoneZoneResolver.Resolve(regionCode, departmentCode)
            .Should().Be(expected);
    }

    [Theory]
    [InlineData("76", "31", "5")]
    [InlineData("76", "34", "4")]
    public void Resolve_SplitsOccitaniaByDepartment(
        string regionCode,
        string departmentCode,
        string expected)
    {
        FrenchTelephoneZoneResolver.Resolve(regionCode, departmentCode)
            .Should().Be(expected);
    }
}
