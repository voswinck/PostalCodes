using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class MyanmarOsmDetailAdapterTests
{
    [Fact]
    public async Task ReadAsync_KeepsObjectEvidenceSeparateFromLocalityClaims()
    {
        const string elements = """
            {"type":"node","id":123,"lat":21.9,"lon":96.1,
             "tags":{"addr:postcode":"05011","addr:city":"A township","name":"A hotel"}},
            {"type":"way","id":456,"center":{"lat":21.8,"lon":96.2},
             "tags":{"addr:postcode":"05012","addr:city":"Another township"}}
            """;
        var records = await ReadAsync(Snapshot(elements));

        records.Should().HaveCount(2);
        records[0].City.Should().BeNull();
        records[0].SuburbOrAddress.Should().BeNull();
        records[0].Latitude.Should().Be(21.9m);
        records[0].SourceUrl.Should().Be("https://www.openstreetmap.org/node/123");
        records[0].SourceRecordKey.Should().HaveLength(64);
        records[1].Latitude.Should().BeNull();
        records[1].Longitude.Should().BeNull();
        records[1].SourceUrl.Should().Be("https://www.openstreetmap.org/way/456");
    }

    [Theory]
    [InlineData("05011", true)]
    [InlineData("123456", true)]
    [InlineData("05-011", false)]
    [InlineData(" 05011", false)]
    [InlineData("05011,05012", false)]
    [InlineData("၀၅၀၁၁", false)]
    public async Task ReadAsync_DoesNotNormalizeMalformedPostcodeClaims(string postcode, bool valid)
    {
        var records = await ReadAsync(Snapshot(
            """{"type":"node","id":1,"lat":21,"lon":96,"tags":{"addr:postcode":"""
            + JsonSerializer.Serialize(postcode) + "}}"));

        PostalCodeValidator.IsValid(records.Single()).Should().Be(valid);
        records.Single().PostalCodeNormalized.Should().Be(postcode);
    }

    [Fact]
    public async Task ReadAsync_RejectsPartialResponseBeforeYieldingAnyRecords()
    {
        var json = Snapshot("""
            {"type":"node","id":1,"lat":21,"lon":96,"tags":{"addr:postcode":"05011"}},
            {"type":"node","id":1,"lat":21,"lon":96,"tags":{"addr:postcode":"05012"}}
            """);
        var yielded = 0;
        using var http = new HttpClient(new StubHandler(json));
        var adapter = new MyanmarOsmDetailAdapter(http);
        var act = async () =>
        {
            await foreach (var _ in adapter.ReadAsync(Manifest(), new IngestRequest(["MM"]), default))
                yielded++;
        };

        await act.Should().ThrowAsync<InvalidDataException>();
        yielded.Should().Be(0);
    }

    [Theory]
    [InlineData("""{"remark":"runtime error","osm3s":{"timestamp_osm_base":"2026-01-01T00:00:00Z"},"elements":[]}""")]
    [InlineData("""{"osm3s":{"timestamp_osm_base":"2026-01-01T00:00:00Z"},"elements":[]}""")]
    [InlineData("""{"elements":[]}""")]
    public async Task ReadAsync_RejectsErrorOrIncompleteSnapshots(string json)
    {
        var act = () => ReadAsync(json);
        await act.Should().ThrowAsync<InvalidDataException>();
    }

    [Fact]
    public async Task ReadAsync_RejectsOtherCountriesAndArchivesWithoutRetrievalTime()
    {
        using var http = new HttpClient(new StubHandler("{}"));
        var adapter = new MyanmarOsmDetailAdapter(http);
        var manifest = Manifest();
        var wrongCountry = async () =>
        {
            await foreach (var _ in adapter.ReadAsync(manifest, new IngestRequest(["TH"]), default)) { }
        };
        await wrongCountry.Should().ThrowAsync<InvalidOperationException>();

        manifest.Settings["archive"] = "unused.json";
        var missingRetrievalTime = async () =>
        {
            await foreach (var _ in adapter.ReadAsync(manifest, new IngestRequest(["MM"]), default)) { }
        };
        await missingRetrievalTime.Should().ThrowAsync<InvalidOperationException>();
    }

    private static async Task<List<PostalCodeRecord>> ReadAsync(string json)
    {
        using var http = new HttpClient(new StubHandler(json));
        var records = new List<PostalCodeRecord>();
        await foreach (var record in new MyanmarOsmDetailAdapter(http)
            .ReadAsync(Manifest(), new IngestRequest(["MM"]), default))
            records.Add(record);
        return records;
    }

    private static SourceManifest Manifest() => new()
    {
        Id = "myanmar-osm-addresses",
        Name = "Myanmar OSM",
        Adapter = MyanmarOsmDetailAdapter.Name,
        Url = "https://example.test/overpass",
        Countries = ["MM"]
    };

    private static string Snapshot(string elements) =>
        """{"osm3s":{"timestamp_osm_base":"2026-01-01T00:00:00Z"},"elements":["""
        + elements + "]}";

    private sealed class StubHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
    }
}
