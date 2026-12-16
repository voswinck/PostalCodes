using System.Text;
using FluentAssertions;
using PostalCodes.Core;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class CensusZctaSourceTests
{
    [Fact]
    public void ChoosesLargestLandOverlapPlace()
    {
        const string csv = """
            OID_ZCTA5_20|GEOID_ZCTA5_20|NAMELSAD_ZCTA5_20|AREALAND_ZCTA5_20|AREAWATER_ZCTA5_20|MTFCC_ZCTA5_20|CLASSFP_ZCTA5_20|FUNCSTAT_ZCTA5_20|OID_PLACE_20|GEOID_PLACE_20|NAMELSAD_PLACE_20|AREALAND_PLACE_20|AREAWATER_PLACE_20|MTFCC_PLACE_20|CLASSFP_PLACE_20|FUNCSTAT_PLACE_20|AREALAND_PART|AREAWATER_PART
            1|02101|ZCTA5 02101|100|0|G6350|B5|S|2|2507000|Small town|50|0|G4110|U1|A|20|0
            1|02101|ZCTA5 02101|100|0|G6350|B5|S|3|2507200|Boston city|1000|0|G4110|U1|A|80|0
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var place = CensusZctaParser.ReadPlaceRelationships(stream)["02101"];

        place.PlaceCode.Should().Be("2507200");
        place.Name.Should().Be("Boston");
    }

    [Fact]
    public void ParsesGazetteerAndMapsTerritoryCountry()
    {
        const string gazetteer = """
            GEOID|GEOIDFQ|ALAND|AWATER|ALAND_SQMI|AWATER_SQMI|INTPTLAT|INTPTLONG
            00820|860Z200US00820|100|0|1|0|18.34|-64.93
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(gazetteer));
        var place = new CensusZctaPlace("00820", "7801000", "Christiansted", 100);

        var row = CensusZctaParser.ReadGazetteer(
            stream, new Dictionary<string, CensusZctaPlace> { ["00820"] = place }).Single();
        var record = CensusZctaAdapter.ToRecord(
            row, CensusZctaAdapter.CountryForZip(row.PostalCode),
            new Uri("https://example.test/zcta.zip"), DateTimeOffset.UtcNow);

        record.CountryIso.Should().Be("VI");
        record.City.Should().Be("Christiansted");
        record.StatKey.Should().Be("7801000");
    }

    [Theory]
    [InlineData("2507000", "US-MA")]
    [InlineData("0601000", "US-CA")]
    [InlineData(null, null)]
    public void MapsCensusPlaceStateFips(string? placeCode, string? expected)
    {
        CensusZctaAdapter.StateIsoFromPlaceCode(placeCode).Should().Be(expected);
    }
}
