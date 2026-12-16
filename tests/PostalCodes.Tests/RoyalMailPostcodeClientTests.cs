using System.Net;
using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class RoyalMailPostcodeClientTests
{
    [Fact]
    public void ExtractsLoqateKeyFromRoyalMailConfiguration()
    {
        const string html = """
            <script type="application/json">{"loqate":{"loqate":{"key":"BJ92-ZJ43-NW29-EC78"}}}</script>
            """;

        RoyalMailPostcodeClient.ExtractLoqateKey(html).Should().Be("BJ92-ZJ43-NW29-EC78");
    }

    [Fact]
    public async Task ResolvesConsistentPostTownThroughTwoStepLookup()
    {
        var handler = new StubHandler(
            Json("""
                {"Items":[{"Id":"GB|RM|ENG|2PJ-B11","Type":"Postcode","Text":"B11 2PJ","Description":"Golden Hillock Road, Birmingham - More Addresses"}]}
                """),
            Json("""
                {"Items":[
                  {"Id":"1","Type":"Address","Text":"245 Golden Hillock Road","Description":"New Shires Industrial Estate, Birmingham, B11 2PJ"},
                  {"Id":"2","Type":"Address","Text":"247 Golden Hillock Road","Description":"New Shires Industrial Estate, Birmingham, B11 2PJ"}
                ]}
                """));
        using var httpClient = new HttpClient(handler);
        var client = new RoyalMailPostcodeClient(httpClient);

        await client.InitializeAsync("TEST-KEY", CancellationToken.None);
        var place = await client.FindPlaceAsync("B112PJ", CancellationToken.None);

        place!.City.Should().Be("New Shires Industrial Estate");
        place.SuburbOrAddress.Should().Be("Golden Hillock Road");
        handler.Requests.Should().HaveCount(2);
        handler.Requests[0].RequestUri!.Query.Should().Contain("Container=");
        handler.Requests[1].RequestUri!.Query.Should().Contain("Container=GB%7CRM%7CENG%7C2PJ-B11");
        handler.Requests[1].Headers.GetValues("Origin").Should().ContainSingle()
            .Which.Should().Be("https://www.royalmail.com");
    }

    [Fact]
    public void RejectsConflictingAddressPostTowns()
    {
        var items = new[]
        {
            new RoyalMailPostcodeClient.FindItem(
                "1", "Address", "One", "First locality, Birmingham, B11 2PJ"),
            new RoyalMailPostcodeClient.FindItem(
                "2", "Address", "Two", "Second locality, Coventry, B11 2PJ")
        };

        var action = () => RoyalMailPostcodeClient.SelectCanonicalPlace("B11 2PJ", items);

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void ExtractsLocalityAndCommonAddressFromReturnedRecords()
    {
        var items = new[]
        {
            new RoyalMailPostcodeClient.FindItem(
                "1", "Address", "Colliestown Farm",
                "Torphins, Banchory, AB31 4JN"),
            new RoyalMailPostcodeClient.FindItem(
                "2", "Address", "Colliestown Farm Kennels, Colliestown Farm",
                "Torphins, Banchory, AB31 4JN")
        };

        var place = RoyalMailPostcodeClient.SelectCanonicalPlace("AB31 4JN", items);

        place.Should().BeEquivalentTo(
            new RoyalMailPostcodeResult("Torphins", "Colliestown Farm"));
    }

    [Fact]
    public async Task AcceptsDirectAddressResultsWithoutPostcodeContainer()
    {
        var handler = new StubHandler(Json("""
            {"Items":[
              {"Id":"1","Type":"Address","Text":"Colliestown Farm","Description":"Torphins, Banchory, AB31 4JN"},
              {"Id":"2","Type":"Address","Text":"Colliestown Farm Kennels, Colliestown Farm","Description":"Torphins, Banchory, AB31 4JN"}
            ]}
            """));
        using var httpClient = new HttpClient(handler);
        var client = new RoyalMailPostcodeClient(httpClient);
        await client.InitializeAsync("TEST-KEY", CancellationToken.None);

        var result = await client.FindPlaceAsync("AB314JN", CancellationToken.None);

        result.Should().BeEquivalentTo(
            new RoyalMailPostcodeResult("Torphins", "Colliestown Farm"));
        handler.Requests.Should().ContainSingle();
    }

    [Fact]
    public void FallsBackToLocalityAndIgnoresMismatchedAddressPostcode()
    {
        var items = new[]
        {
            new RoyalMailPostcodeClient.FindItem(
                "locality", "Locality", "Woking", "More Addresses"),
            new RoyalMailPostcodeClient.FindItem(
                "street", "Street", "Walton Road", "Woking, GU21 - More Addresses"),
            new RoyalMailPostcodeClient.FindItem(
                "address", "Address", "Woodside, Chertsey Road",
                "Horsell, Woking, GU21 5NQ")
        };

        RoyalMailPostcodeClient.SelectCanonicalPlace("GU21 5QW", items)
            .Should().BeEquivalentTo(new RoyalMailPostcodeResult("Woking", null));
    }

    [Fact]
    public void FallsBackToLocalityWhenAllAddressesHaveOtherPostcodes()
    {
        var items = new[]
        {
            new RoyalMailPostcodeClient.FindItem(
                "locality", "Locality", "Huntly, AB54", "More Addresses"),
            new RoyalMailPostcodeClient.FindItem(
                "address-1", "Address", "Huntly Coachbuilders, Westcroft, Deveron Road",
                "Huntly, AB54 8DU"),
            new RoyalMailPostcodeClient.FindItem(
                "address-2", "Address", "Townfield House, Gladstone Road",
                "Huntly, AB54 8BU")
        };

        RoyalMailPostcodeClient.SelectCanonicalPlace("AB54 8UH", items)
            .Should().BeEquivalentTo(new RoyalMailPostcodeResult("Huntly", null));
    }

    [Fact]
    public void LeavesAmbiguousFallbackLocalitiesUnresolved()
    {
        var items = new[]
        {
            new RoyalMailPostcodeClient.FindItem(
                "locality-1", "Locality", "Rawcliffe, Goole, DN14", "More Addresses"),
            new RoyalMailPostcodeClient.FindItem(
                "locality-2", "Locality", "Rawcliffe Bridge, Goole, DN14", "More Addresses")
        };

        RoyalMailPostcodeClient.SelectCanonicalPlace("DN14 8JR", items).Should().BeNull();
    }

    private static HttpResponseMessage Json(string content) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(content, Encoding.UTF8, "application/json")
        };

    private sealed class StubHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _responses = new(responses);

        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Task.FromResult(_responses.Dequeue());
        }
    }
}
