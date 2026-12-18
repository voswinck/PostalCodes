using System.Text;
using FluentAssertions;
using PostalCodes.Core;
using PostalCodes.SqlServer;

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

    [Fact]
    public void DoesNotAssignAnUnselectedNearbyLocalitysPrefix()
    {
        var places = new Dictionary<string, LibPhoneAreaRecord[]>
        {
            ["THANLYIN"] = [new("9556483", "Thanlyin", "56483")]
        };
        (string Name, bool Primary, bool Source, int Rank)[] candidates =
        [
            ("Thaketa Township", false, true, 9999),
            ("Thaketa Township", true, false, 1),
            ("Thanlyin", false, false, 2)
        ];

        LibPhoneGeocodingIngestionService.FindMatchingPlace(candidates, places)
            .Should().BeNull();
    }

    [Fact]
    public void UsesPrimaryLocalityOrExactSourceName()
    {
        var places = new Dictionary<string, LibPhoneAreaRecord[]>
        {
            ["YANGON"] = [new("9511", "Yangon", "11")],
            ["MONYWA"] = [new("9571470", "Monywa", "71470")]
        };
        (string Name, bool Primary, bool Source, int Rank)[] candidates =
        [
            ("Monywa", false, true, 9999),
            ("Yangon", true, false, 1)
        ];

        LibPhoneGeocodingIngestionService.FindMatchingPlace(candidates, places)!
            .Value.Name.Should().Be("Yangon");
        LibPhoneGeocodingIngestionService.FindMatchingPlace([candidates[0]], places)!
            .Value.Name.Should().Be("Monywa");
        LibPhoneGeocodingIngestionService.FindMatchingPlace(
            [candidates[0], ("Thaketa Township", true, false, 1)], places)
            .Should().BeNull();
    }
}
