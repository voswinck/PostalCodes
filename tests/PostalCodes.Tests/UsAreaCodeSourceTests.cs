using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class UsAreaCodeSourceTests
{
    [Fact]
    public void ParsesRavisorgAreaCodeCities()
    {
        const string csv = """
            201,Bayonne,"New Jersey",US,40.66871,-74.11431
            202,Washington,"District of Columbia",US,38.89511,-77.03637
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var rows = UsAreaCodeCityParser.Parse(stream).ToArray();

        rows.Should().HaveCount(2);
        rows[0].StateIso.Should().Be("US-NJ");
        rows[1].StateIso.Should().Be("US-DC");
    }
}
