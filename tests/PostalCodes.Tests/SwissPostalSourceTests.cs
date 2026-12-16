using System.Text;
using FluentAssertions;
using PostalCodes.Core;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class SwissPostalSourceTests
{
    [Fact]
    public void ParsesSwisstopoLocalityCsv()
    {
        const string csv = """
            Ortschaftsname;PLZ4;Zusatzziffer;ZIP_ID;Gemeindename;BFS-Nr;Kantonskürzel;Adressenanteil;E;N;Sprache;Validity
            Lausanne;1003;00;150;Lausanne;5586;VD;100 %;2538093.000;1152461.000;fr;2008-07-01
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var row = SwissPostalLocalityParser.Parse(stream).Single();

        row.PostalCode.Should().Be("1003");
        row.Locality.Should().Be("Lausanne");
        row.CantonCode.Should().Be("VD");
        row.ValidFrom.Should().Be(DateOnly.Parse("2008-07-01"));
    }

    [Fact]
    public void TransformsLv95AndMapsSwissStateIso()
    {
        var row = new SwissPostalLocality(
            "1003", "Lausanne", "Lausanne", "5586", "VD", "150",
            2_538_093, 1_152_461, DateOnly.Parse("2008-07-01"));

        var record = SwisstopoPostalAdapter.ToRecord(
            row, "CH", new Uri("https://example.test/swisstopo.zip"),
            DateTimeOffset.Parse("2026-12-16T00:00:00Z"));

        record.City.Should().Be("Lausanne");
        record.StateIso.Should().Be("CH-VD");
        record.Latitude.Should().BeInRange(46m, 47m);
        record.Longitude.Should().BeInRange(6m, 7m);
        record.CountryCallingCode.Should().Be("+41");
    }

    [Theory]
    [InlineData("Vaduz", "LI-11")]
    [InlineData("Schaan", "LI-07")]
    [InlineData("Unknown", null)]
    public void MapsLiechtensteinMunicipalitiesToIso(string municipality, string? iso)
    {
        SwisstopoPostalAdapter.LiechtensteinStateIso(municipality).Should().Be(iso);
    }
}
