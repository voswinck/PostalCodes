using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class GermanAreaCodeDirectoryParserTests
{
    [Fact]
    public void Parse_ReadsAreaCodesAndIgnoresDosEndOfFileMarker()
    {
        const string source =
            "Ortsnetzkennzahl;Ortsnetzname;KennzeichenAktiv\n"
            + "30;Berlin;1\n"
            + "39998;Inaktiv;0\n"
            + "\u001A";
        using var stream = new MemoryStream(Encoding.Latin1.GetBytes(source));

        var records = GermanAreaCodeDirectoryParser.Parse(stream, "2026-08-10");

        records.Should().BeEquivalentTo(
            [
                new GermanAreaCodeRecord("30", "Berlin", true, "2026-08-10"),
                new GermanAreaCodeRecord("39998", "Inaktiv", false, "2026-08-10")
            ]);
    }

    [Fact]
    public void Parse_RejectsMalformedRows()
    {
        const string source =
            "Ortsnetzkennzahl;Ortsnetzname;KennzeichenAktiv\n"
            + "30;Berlin;unknown\n";
        using var stream = new MemoryStream(Encoding.Latin1.GetBytes(source));

        var action = () => GermanAreaCodeDirectoryParser.Parse(stream, "2026-08-10");

        action.Should().Throw<InvalidDataException>();
    }
}
