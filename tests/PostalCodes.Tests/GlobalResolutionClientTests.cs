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

    private static HttpResponseMessage Response(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class StubHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(response);
    }
}
