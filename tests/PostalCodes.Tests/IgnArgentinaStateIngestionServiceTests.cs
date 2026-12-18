using System.Text;
using FluentAssertions;
using NetTopologySuite.Geometries;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class IgnArgentinaStateIngestionServiceTests
{
    [Theory]
    [InlineData("02", "AR-C")]
    [InlineData("06", "AR-B")]
    [InlineData("30", "AR-E")]
    [InlineData("82", "AR-S")]
    public async Task MapsOfficialProvinceCodesAndPreservesGeometry(string code, string state)
    {
        await using var stream = Province(code);
        var result = await IgnArgentinaStateIngestionService.ParseProvinceAsync(
            stream, code, CancellationToken.None);

        result.StateIso.Should().Be(state);
        result.Prepared.Covers(GeometryFactory.Default.CreatePoint(new Coordinate(0.5, 0.5)))
            .Should().BeTrue();
        result.Prepared.Covers(GeometryFactory.Default.CreatePoint(new Coordinate(2, 2)))
            .Should().BeFalse();
    }

    [Fact]
    public async Task RejectsMismatchedProvinceAndCrs()
    {
        await using var wrongProvince = Province("02");
        var mismatch = () => IgnArgentinaStateIngestionService.ParseProvinceAsync(
            wrongProvince, "06", CancellationToken.None);
        await mismatch.Should().ThrowAsync<InvalidDataException>();

        await using var wrongCrs = Province("06", "EPSG:3857");
        var crs = () => IgnArgentinaStateIngestionService.ParseProvinceAsync(
            wrongCrs, "06", CancellationToken.None);
        await crs.Should().ThrowAsync<InvalidDataException>();
    }

    private static MemoryStream Province(string code, string crs = "urn:ogc:def:crs:EPSG::4326") =>
        new(Encoding.UTF8.GetBytes($$$"""
            {"type":"FeatureCollection","crs":{"properties":{"name":"{{{crs}}}"}},"features":[
              {"properties":{"in1":"{{{code}}}"},"geometry":{"type":"Polygon",
                "coordinates":[[[0,0],[1,0],[1,1],[0,1],[0,0]]]}}
            ]}
            """));
}
