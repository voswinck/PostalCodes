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

    [Fact]
    public void UpgradesRecognizedSchemaViewWithoutDroppingOtherExpressions()
    {
        const string oldView = """
            CREATE VIEW geo.vwPostalCode AS
            SELECT CASE WHEN observation.CountryIso = 'FR' THEN 1 END AS CustomValue
            FROM observations AS observation
            OUTER APPLY
            (
              SELECT candidate.StateIso
              FROM geo.PostalCodeResolution AS candidate
              WHERE candidate.CountryIso = observation.CountryIso
                AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized
                  AND NOT EXISTS (SELECT 1)
            ) AS resolution
            OUTER APPLY
            (SELECT 1 AS City) AS city;
            """;
        var upgraded = IgnArgentinaStateIngestionService.UpgradeSchemaView(oldView);

        upgraded.Should().StartWith("ALTER VIEW geo.vwPostalCode");
        upgraded.Should().Contain("END AS CustomValue");
        upgraded.Should().Contain("AS ignState");
        upgraded.Should().Contain("candidate.SourceId <> N'ign-ar-provincia'");
        upgraded.Should().Contain("= observation.ObservationId");

        var unrecognized = () => IgnArgentinaStateIngestionService.UpgradeSchemaView("CREATE VIEW custom AS SELECT 1");
        unrecognized.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void UpgradesRecognizedGenericViewWithoutDiscardingCustomExpressions()
    {
        const string oldView = """
            CREATE VIEW geo.vwPostalCode AS
            SELECT 1 AS CustomValue
            FROM observations AS observation
            OUTER APPLY
            (
              SELECT candidate.StateIso
              FROM geo.PostalCodeResolution AS candidate
              WHERE candidate.CountryIso = observation.KeyCountryIso
                AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized
                  AND NOT EXISTS (SELECT 1)
            ) AS resolution
            OUTER APPLY
            (
              SELECT boundary.StateIso FROM geo.PostalCodeResolution AS boundary
              WHERE boundary.CountryIso = observation.KeyCountryIso
                AND boundary.SourceId = N'geoboundaries-adm1'
              ORDER BY boundary.RetrievedAtUtc DESC
            ) AS boundaryState;
            """;
        var upgraded = IgnArgentinaStateIngestionService.UpgradeGenericView(oldView);

        upgraded.Should().StartWith("ALTER VIEW geo.vwPostalCode");
        upgraded.Should().Contain("1 AS CustomValue");
        upgraded.Should().Contain("candidate.SourceId <> N'ign-ar-provincia'");
        upgraded.Should().Contain("boundary.SourceId = N'ign-ar-provincia'");
        upgraded.Should().Contain("= observation.ObservationId");
    }

    private static MemoryStream Province(string code, string crs = "urn:ogc:def:crs:EPSG::4326") =>
        new(Encoding.UTF8.GetBytes($$$"""
            {"type":"FeatureCollection","crs":{"properties":{"name":"{{{crs}}}"}},"features":[
              {"properties":{"in1":"{{{code}}}"},"geometry":{"type":"Polygon",
                "coordinates":[[[0,0],[1,0],[1,1],[0,1],[0,0]]]}}
            ]}
            """));
}
