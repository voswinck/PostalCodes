using System.Net;
using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class GlobalResolutionClientTests
{
    [Fact]
    public async Task GoogleGlobalClientRequiresExactCountryAndPostcode()
    {
        const string json = """
            {"status":"OK","results":[{
              "place_id":"exact",
              "types":["postal_code"],
              "address_components":[
                {"long_name":"02101","short_name":"02101","types":["postal_code"]},
                {"long_name":"Boston","short_name":"Boston","types":["locality"]},
                {"long_name":"Massachusetts","short_name":"MA","types":["administrative_area_level_1"]},
                {"long_name":"United States","short_name":"US","types":["country"]}
              ],
              "geometry":{"location":{"lat":42.36,"lng":-71.06}}
            }]}
            """;
        using var http = new HttpClient(new StubHandler(Response(json)));
        var resolver = new GoogleGlobalGeocodingClient(
            http, "TEST-KEY", Iso3166SubdivisionResolver.Default);

        var result = await resolver.ResolveAsync("US", "02101", CancellationToken.None);

        result.Should().NotBeNull();
        result!.City.Should().Be("Boston");
        result.StateIso.Should().Be("US-MA");
        result.PrecisionScore.Should().Be(100);
    }

    [Fact]
    public async Task WikidataResolverKeepsLargestPopulationCandidatePerPostcode()
    {
        const string json = """
            {
              "results":{"bindings":[
                {
                  "item":{"value":"https://www.wikidata.org/entity/Q1"},
                  "postal":{"value":"1000"},
                  "itemLabel":{"value":"Small"},
                  "population":{"value":"100"}
                },
                {
                  "item":{"value":"https://www.wikidata.org/entity/Q2"},
                  "postal":{"value":"1000"},
                  "itemLabel":{"value":"Large"},
                  "population":{"value":"10000"},
                  "article":{"value":"https://en.wikipedia.org/wiki/Large"}
                }
              ]}
            }
            """;
        using var http = new HttpClient(new StubHandler(Response(json)));

        var rows = await new WikidataPostalResolver(http)
            .ResolveAsync("XX", CancellationToken.None);

        rows.Should().ContainSingle();
        rows[0].City.Should().Be("Large");
        rows[0].Population.Should().Be(10000);
        rows[0].WikipediaUrl.Should().Contain("wikipedia.org");
    }

    [Fact]
    public async Task WikipediaResolverExtractsCoordinateAndPopulationEvidence()
    {
        const string json = """
            {
              "batchcomplete":true,
              "query":{"pages":[{
                "pageid":1,
                "title":"Example",
                "extract":"The municipality had a population of 12,345 people.",
                "coordinates":[{"lat":47.1,"lon":8.2}]
              }]}
            }
            """;
        using var http = new HttpClient(new StubHandler(Response(json)));

        var result = await new WikipediaPlaceResolver(http)
            .ResolveAsync("Example", CancellationToken.None);

        result.Should().NotBeNull();
        result!.Population.Should().Be(12345);
        result.Latitude.Should().Be(47.1m);
        result.Longitude.Should().Be(8.2m);
        result.PageUrl.Should().Contain("curid=1");
    }

    [Fact]
    public async Task WikidataEntityFallbackRequiresExactPostalClaim()
    {
        const string search = """
            {"search":[{"id":"Q1","label":"Example"}]}
            """;
        const string entity = """
            {"entities":{"Q1":{
              "claims":{
                "P281":[{"mainsnak":{"datavalue":{"value":"8001"}}}],
                "P625":[{"mainsnak":{"datavalue":{"value":{"latitude":47.1,"longitude":8.2}}}}],
                "P1082":[{"mainsnak":{"datavalue":{"value":"12345"}}}]
              },
              "sitelinks":{"enwiki":{"title":"Example","url":"https://en.wikipedia.org/wiki/Example"}}
            }}}
            """;
        var handler = new StubHandler(
            Response(search), Response(entity), Response(
                """{"batchcomplete":true,"query":{"pages":[{"pageid":1,"title":"Example","extract":"Population 12,345."}]}}"""));
        using var http = new HttpClient(handler);
        var resolver = new WikidataEntityPostalResolver(
            http, new WikipediaPlaceResolver(http));

        var exact = await resolver.ResolveAsync(
            "CH", "8001", "Example", CancellationToken.None);
        exact.Should().NotBeNull();
        exact!.City.Should().Be("Example");
        exact.Population.Should().Be(12345);
        exact.WikipediaUrl.Should().Contain("wikipedia.org");
    }

    private static HttpResponseMessage Response(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class StubHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> queue = new(responses);
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(queue.Dequeue());
    }
}
