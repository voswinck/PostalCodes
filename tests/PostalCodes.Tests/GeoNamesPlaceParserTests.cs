using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class GeoNamesPlaceParserTests
{
    [Fact]
    public void KeepsOnlyPopulatedPlacesAndResolvesIsoState()
    {
        const string row =
            "123\tExample\tExample\t\t48.2\t16.3\tP\tPPLA\tAT\t\t01\t00\t\t\t12000\t\t200\tEurope/Vienna\t2026-01-01";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(row));

        var place = GeoNamesPlaceParser.Parse(stream, "test", "version").Single();

        place.Name.Should().Be("Example");
        place.Population.Should().Be(12000);
        place.StateIso.Should().Be("AT-1");
        place.IsAdministrativeCenter.Should().BeTrue();
    }
}
