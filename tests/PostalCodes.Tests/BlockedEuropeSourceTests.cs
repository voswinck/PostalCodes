using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class BlockedEuropeSourceTests
{
    [Fact]
    public void ParsesGreeceTercetCrosswalk()
    {
        const string csv = "NUTS3;CODE\n'EL303';'11142'\n'EL642';'34016'";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var rows = TercetPostalParser.Parse(stream).ToArray();

        rows.Should().HaveCount(2);
        rows[1].Should().Be(new TercetPostalRecord("EL642", "34016"));
    }

    [Fact]
    public void ParsesBosniaWikipediaForms()
    {
        const string wiki = """
            * 72286 – [[Babanovac]], BH Pošta
            * 78000 – [[Banja Luka]], Pošte Srpske
            * 72256 – {{ill|Bila (Vitez)|bs}}, HP Mostar
            * 76204 – [[Bijela (Brčko)|Bijela]], HP Mostar
            """;

        var rows = BosniaWikipediaPostalParser.Parse(wiki).ToArray();

        rows.Should().HaveCount(4);
        rows[2].Place.Should().Be("Bila (Vitez)");
        rows[3].Place.Should().Be("Bijela");
    }
}
