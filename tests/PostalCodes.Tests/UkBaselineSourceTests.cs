using System.Text;
using FluentAssertions;
using PostalCodes.Core;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class UkBaselineSourceTests
{
    [Fact]
    public void OnspdParserSkipsTerminatedRowsAndPreservesUkIdentityCodes()
    {
        const string csv = """
            pcds,doterm,ctry25cd,lad25cd,wd25cd,lat,long,gridind,oa11cd,oa21cd
            "BT1 1AA",,N92000002,N09000003,N08000322,54.602438,-5.922291,1,N00001131,N20000855
            "GY1 1AA",,L93000001,L99999999,L99999999,99.999999,0,9,L99999999,L99999999
            "AB1 0AA",199606,S92000003,S12000033,S13002843,57.1,-2.2,1,S00090303,S00137176
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var rows = OnspdPostcodeParser.Parse(stream).ToArray();

        rows.Should().HaveCount(2);
        rows[0].StatKey.Should().Be("N20000855");
        OnspdAdapter.ResolveCountry(rows[0].PostalCode, rows[0].CountryCode)
            .Should().Be(("GB", "GB-NIR"));
        rows[1].Latitude.Should().BeNull();
        rows[1].Longitude.Should().BeNull();
        OnspdAdapter.ResolveCountry(rows[1].PostalCode, rows[1].CountryCode)
            .Should().Be(("GG", null));
    }

    [Fact]
    public void DoogalBaselineParserReadsActivePostalObservationFields()
    {
        const string csv = """
            Postcode,In Use?,Latitude,Longitude,Country,District,Ward,District Code,Ward Code,Built up area,Population,Census output area,Census output area 2021,Roads
            "SW1A 1AA",Yes,51.501,-0.141,England,Westminster,St James's,E09000033,E05013806,London,18,E00023931,E00175236,Downing Street
            "AB1 0AA",No,57.101,-2.242,Scotland,Aberdeen City,Lower Deeside,S12000033,S13002843,Aberdeen,2,S00090303,S00137176,
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var rows = DoogalPostcodeParser.ReadPostalCodeRows(stream).ToArray();

        rows.Should().HaveCount(2);
        rows[0].InUse.Should().BeTrue();
        rows[0].Road.Should().Be("Downing Street");
        rows[0].StatKey.Should().Be("E00175236");
        var record = DoogalPostcodeAdapter.ToRecord(
            rows[0],
            DoogalPostcodeAdapter.ResolveCountry(rows[0].Postcode, rows[0].Country),
            "https://example.test/doogal.zip",
            DateTimeOffset.Parse("2026-02-01T00:00:00Z"));
        record.CountryIso.Should().Be("GB");
        record.StateIso.Should().Be("GB-ENG");
        record.City.Should().Be("London");
        record.SuburbOrAddress.Should().Be("Downing Street");
        record.Population.Should().Be(18);
    }

    [Theory]
    [InlineData("GY1 1AA", "L93000001", "GG")]
    [InlineData("JE1 1AA", "L93000001", "JE")]
    [InlineData("IM1 1AA", "M83000003", "IM")]
    public void MapsCrownDependencyPostcodeAreasToIsoCountries(
        string postcode, string countryCode, string expected)
    {
        OnspdAdapter.ResolveCountry(postcode, countryCode).CountryIso.Should().Be(expected);
    }

    [Fact]
    public void MapsBritishForcesPostcodesWithoutInventingAConstituentCountry()
    {
        DoogalPostcodeAdapter.ResolveCountry("BF10AB", null).Should().Be(("GB", null));
    }
}
