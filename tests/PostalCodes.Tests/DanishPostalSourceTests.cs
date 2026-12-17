using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class DanishPostalSourceTests
{
    [Fact]
    public void ParsesListBaseDenmarkPostalRows()
    {
        const string csv = """
            "Postal Code","Place Name","Region","Municipality","Latitude","Longitude"
            "1050","København K","Capital Region","","55.6806","12.5857"
            "8000","Aarhus C","Central Denmark","Aarhus","56.1500","10.2000"
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var rows = DanishPostalParser.Parse(stream).ToArray();

        rows.Should().HaveCount(2);
        rows[0].StateIso.Should().Be("DK-84");
        rows[1].StateIso.Should().Be("DK-82");
        rows[1].Municipality.Should().Be("Aarhus");
    }

    [Fact]
    public void NormalizesCopenhagenToLocalDanishSpelling()
    {
        DanishLocalityNormalizer.NormalizeCity("Copenhagen")
            .Should().Be("København");
        DanishLocalityNormalizer.NormalizeCity("Copenhagen Municipality")
            .Should().Be("Københavns Kommune");
        DanishLocalityNormalizer.NormalizeCity("Aarhus")
            .Should().Be("Aarhus");
    }
}
