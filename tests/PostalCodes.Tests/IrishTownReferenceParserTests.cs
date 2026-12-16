using System.Text;
using FluentAssertions;
using NetTopologySuite.Geometries;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class IrishTownReferenceParserTests
{
    [Fact]
    public void ParseBoundaries_PreservesMultiplePolygonsAndHoles()
    {
        const string json = """
            {"type":"FeatureCollection","features":[{
              "properties":{"code":"04070383-7373-4213-8a48-c6a8083a2bcb","en":"Athlone"},
              "geometry":{"type":"MultiPolygon","coordinates":[
                [[[0,0],[4,0],[4,4],[0,4],[0,0]],[[1,1],[1,2],[2,2],[2,1],[1,1]]],
                [[[6,0],[7,0],[7,1],[6,1],[6,0]]]
              ]}
            }]}
            """;

        var town = IrishTownReferenceParser.ParseBoundaries(Stream(json)).Should().ContainSingle().Subject;

        town.Geometry.Covers(new Point(0.5, 0.5)).Should().BeTrue();
        town.Geometry.Covers(new Point(1.5, 1.5)).Should().BeFalse();
        town.Geometry.Covers(new Point(6.5, 0.5)).Should().BeTrue();
    }

    [Fact]
    public void ParsePopulations_RetainsMissingValuesAndRejectsDuplicateKeys()
    {
        const string guid = "04070383-7373-4213-8a48-c6a8083a2bcb";
        var result = IrishTownReferenceParser.ParsePopulations(Stream(
            """{"features":[{"attributes":{"GUID":"GUID_VALUE","T1_1AGETT":null}}]}""".Replace("GUID_VALUE", guid)));

        result[guid].Should().BeNull();
        var duplicate = """{"features":[{"attributes":{"GUID":"GUID_VALUE","T1_1AGETT":1}},{"attributes":{"GUID":"GUID_VALUE","T1_1AGETT":2}}]}""".Replace("GUID_VALUE", guid);
        var action = () => IrishTownReferenceParser.ParsePopulations(Stream(duplicate));
        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void ParsePopulations_RejectsIncompleteServiceResponse()
    {
        var action = () => IrishTownReferenceParser.ParsePopulations(
            Stream("""{"exceededTransferLimit":true,"features":[]}"""));

        action.Should().Throw<InvalidDataException>();
    }

    private static MemoryStream Stream(string json) => new(Encoding.UTF8.GetBytes(json));
}
