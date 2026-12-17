using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class LibPhoneGeocodingSourceTests
{
    [Fact]
    public void ParsesAreaPrefixesAndGeoNamesCallingCode()
    {
        const string geocoding = """
            # comment
            49201|Essen
            49202|Wuppertal
            """;
        const string countries = "DE\tDEU\t276\tGM\tGermany\tBerlin\t0\t0\tEU\t.de\tEUR\tEuro\t49\t[0-9]{5}\tpostal\tdeu\t2921044\t";
        using var countryStream = new MemoryStream(Encoding.UTF8.GetBytes(countries));
        using var geocodingStream = new MemoryStream(Encoding.UTF8.GetBytes(geocoding));

        LibPhoneGeocodingParser.CallingCode(countryStream, "DE").Should().Be("49");
        var rows = LibPhoneGeocodingParser.Parse(geocodingStream, "49").ToArray();

        rows.Should().HaveCount(2);
        rows[0].AreaCode.Should().Be("201");
        rows[0].PlaceName.Should().Be("Essen");
    }
}
