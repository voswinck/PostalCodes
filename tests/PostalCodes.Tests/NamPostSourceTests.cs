using FluentAssertions;
using PostalCodes.Core;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class NamPostSourceTests
{
    [Fact]
    public void ParsesOfficialRegionTableAndMapsIso()
    {
        const string html = """
            <table>
              <tr><th>KHOMAS REGION</th><th>Post Code</th></tr>
              <tr><td>Windhoek</td><td>10005</td></tr>
            </table>
            """;

        var source = NamPostPostalParser.Parse(html).Single();
        var record = NamPostAdapter.ToRecord(
            source, new Uri("https://example.test/nampost"), DateTimeOffset.UtcNow);

        source.Region.Should().Be("KHOMAS");
        record.City.Should().Be("Windhoek");
        record.StateIso.Should().Be("NA-KH");
        record.CountryCallingCode.Should().Be("+264");
        record.Latitude.Should().BeNull();
    }
}
