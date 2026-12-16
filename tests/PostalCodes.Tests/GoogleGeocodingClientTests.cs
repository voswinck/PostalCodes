using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class GoogleGeocodingClientTests
{
    [Fact]
    public async Task SelectsGoolePostTownInsteadOfRawcliffeBridgeLocality()
    {
        var handler = new StubHandler(Response(ExactResult("Goole")));
        using var http = new HttpClient(handler);

        var city = await new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN14 8JR", CancellationToken.None);

        city.Should().Be("Goole");
        handler.Requests.Should().ContainSingle();
        handler.Requests[0].Query.Should().Contain("address=DN14%208JR%2C%20UK")
            .And.Contain("components=country%3AGB%7Cpostal_code%3ADN14%208JR");
    }

    [Theory]
    [InlineData("DN14 8JS", "GB", false)]
    [InlineData("DN14 8JR", "US", false)]
    [InlineData("DN14 8JR", "GB", true)]
    public async Task RejectsWrongPostcodeCountryAndPartialMatches(string postcode, string country, bool partial)
    {
        using var http = new HttpClient(new StubHandler(Response(
            ExactResult("Goole", postcode, country, partial))));

        var city = await new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None);

        city.Should().BeNull();
    }

    [Fact]
    public async Task UsesLocalityOnlyWhenNoPostalTownExists()
    {
        var json = ExactResult("Goole").Replace(
            """{"long_name":"Goole","types":["postal_town"]},""", "");
        using var http = new HttpClient(new StubHandler(Response(json)));

        (await new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None)).Should().Be("Rawcliffe Bridge");
    }

    [Fact]
    public async Task DoesNotChooseBetweenConflictingExactCities()
    {
        using var first = JsonDocument.Parse(ExactResult("Goole"));
        using var second = JsonDocument.Parse(ExactResult("Other town"));
        var json = """{"status":"OK","results":["""
            + first.RootElement.GetProperty("results")[0].GetRawText() + ","
            + second.RootElement.GetProperty("results")[0].GetRawText() + "]}";
        using var http = new HttpClient(new StubHandler(Response(json)));

        (await new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None)).Should().BeNull();
    }

    [Fact]
    public async Task ReturnsNullForZeroResults()
    {
        using var http = new HttpClient(new StubHandler(Response("""{"status":"ZERO_RESULTS","results":[]}""")));

        (await new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None)).Should().BeNull();
    }

    [Theory]
    [InlineData("North Ward")]
    [InlineData("North wArD  ")]
    [InlineData("First/Second")]
    [InlineData("First, Second")]
    public async Task RejectsInvalidCityNames(string city)
    {
        using var http = new HttpClient(new StubHandler(Response(ExactResult(city))));
        var action = () => new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None);

        await action.Should().ThrowAsync<InvalidDataException>();
    }

    [Fact]
    public async Task AcceptsCityContainingWardAsPartOfAWord()
    {
        using var http = new HttpClient(new StubHandler(Response(ExactResult("Wardington"))));

        (await new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None)).Should().Be("Wardington");
    }

    [Fact]
    public async Task SurfacesDeniedRequestsWithoutLeakingProviderErrorText()
    {
        using var http = new HttpClient(new StubHandler(Response(
            """{"status":"REQUEST_DENIED","error_message":"secret TEST-KEY"}""")));

        var action = () => new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None);

        var exception = await action.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("denied").And.NotContain("TEST-KEY");
    }

    [Fact]
    public async Task RetriesTransientProviderErrors()
    {
        var handler = new StubHandler(
            Response("""{"status":"UNKNOWN_ERROR"}"""), Response(ExactResult("Goole")));
        using var http = new HttpClient(handler);

        (await new GoogleGeocodingClient(http, "TEST-KEY")
            .FindCityAsync("DN148JR", CancellationToken.None)).Should().Be("Goole");
        handler.Requests.Should().HaveCount(2);
    }

    private static string ExactResult(
        string city, string postcode = "DN14 8JR", string country = "GB", bool partial = false) => $$"""
        {"status":"OK","results":[{"partial_match":{{partial.ToString().ToLowerInvariant()}},"address_components":[
          {"long_name":"{{postcode}}","types":["postal_code"]},
          {"long_name":"Rawcliffe Bridge","types":["locality"]},
          {"long_name":"{{city}}","types":["postal_town"]},
          {"long_name":"United Kingdom","short_name":"{{country}}","types":["country"]}
        ]}]}
        """;

    private static HttpResponseMessage Response(string json) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };

    private sealed class StubHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> queue = new(responses);
        public List<Uri> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request.RequestUri!);
            return Task.FromResult(queue.Dequeue());
        }
    }
}
