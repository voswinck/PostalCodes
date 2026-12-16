using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class NanpaAreaCodeTests
{
    [Fact]
    public void ParsesNanpaCountryAndTerritoryMappings()
    {
        const string csv = """
            File Date,12/16/2026
            NPA_ID,type_of_code,ASSIGNABLE,EXPLANATION,RESERVED,ASSIGNED,ASSIGNMENT_DT,USE,LOCATION,COUNTRY,IN_SERVICE,IN_SERVICE_DT,STATUS,PLANNING_LETTERS,NOTES,OVERLAY,OVERLAY_COMPLEX,PARENT_NPA_ID,SERVICE,TIME_ZONE,AREA_SERVED,MAP,IN_JEOPARDY,RELIEF_PLANNING_IN_PROGRESS
            340,General Purpose Code,Yes,,No,Yes,29-Apr-1997,G,VI,US,Y,01-Jun-1997,,056,,No,,809,,A,,,No,No
            787,General Purpose Code,Yes,,No,Yes,11-Dec-1995,G,PR,US,Y,01-Mar-1996,,259,,Yes,787/939,809,,A,,,No,No
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var rows = NanpaAreaCodeParser.Parse(stream).ToArray();

        rows.Should().HaveCount(2);
        rows[0].CountryIso.Should().Be("VI");
        rows[1].CountryIso.Should().Be("PR");
        rows[1].Overlay.Should().BeTrue();
    }
}
