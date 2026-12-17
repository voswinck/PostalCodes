using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class EurostatLauSourceTests
{
    [Fact]
    public void ParsesOfficialEuropeanMunicipalityRows()
    {
        const string csv = """
            GISCO_ID,CNTR_CODE,LAU_ID,LAU_NAME,POP_2023,POP_DENS_2023,AREA_KM2,YEAR
            DE_07143231,DE,"071432",Hahn bei Marienberg,463,10,22,2023
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var row = EurostatLauParser.Parse(stream).Should().ContainSingle().Subject;

        row.CountryIso.Should().Be("DE");
        row.Name.Should().Be("Hahn bei Marienberg");
        row.Population.Should().Be(463);
        row.Year.Should().Be(2023);
    }
}
