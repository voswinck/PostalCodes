using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class CanadianPostalSourceTests
{
    [Fact]
    public void ParsesDedolistPostalAndAreaRows()
    {
        const string postal = """
            city,province-code,country-code,postal-code,latitude,longitude
            Calgary,AB,CA,T2E6M4,51.0478,-114.0585
            """;
        const string area = """
            area-code,city,province,country,latitude,longitude
            403,Calgary,Alberta,CA,51.0447,-114.0719
            """;
        using var postalStream = new MemoryStream(Encoding.UTF8.GetBytes(postal));
        using var areaStream = new MemoryStream(Encoding.UTF8.GetBytes(area));

        CanadianPostalCsvParser.ParsePostal(postalStream)
            .Should().ContainSingle().Which.PostalCode.Should().Be("T2E6M4");
        CanadianPostalCsvParser.ParseAreaCodes(areaStream)
            .Should().ContainSingle().Which.AreaCode.Should().Be("403");
    }
}
