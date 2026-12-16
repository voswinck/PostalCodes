using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class FrenchPostalSourceTests
{
    [Theory]
    [InlineData("974", "RE")]
    [InlineData("976", "YT")]
    [InlineData("987", "PF")]
    [InlineData("988", "NC")]
    [InlineData("75", "FR")]
    public void MapsOverseasDepartmentsToIsoCountries(string department, string expected)
    {
        FrenchPostalDatasetAdapter.CountryIso(department).Should().Be(expected);
    }

    [Theory]
    [InlineData("RE", "+262")]
    [InlineData("YT", "+262")]
    [InlineData("NC", "+687")]
    [InlineData("FR", "+33")]
    public void MapsCountryCallingCode(string country, string expected)
    {
        FrenchPostalDatasetAdapter.CountryCallingCode(country).Should().Be(expected);
    }
}
