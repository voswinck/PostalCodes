using System.Net;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class WikipediaEnclaveClientTests
{
    private static readonly WikipediaEnclaveReference Reference = WikipediaEnclaveClient.References.Single();
    private const string Article = """
        <h1><span class="mw-page-title-main">Jungholz</span></h1>
        <table class="infobox">
        <tr><th>Country</th><td>Austria</td></tr>
        <tr><th>Coordinates</th><td><a href="https://geohack.toolforge.org/?params=47_34_25_N_10_26_50_E_type:city(301)_region:AT-7">Map</a></td></tr>
        <tr><th>Area</th><td></td></tr><tr><th>• Total</th><td>7.06</td></tr>
        <tr><th>Population (2018-01-01)<sup>2</sup></th><td></td></tr>
        <tr><th>• Total</th><td>301<sup>3</sup></td></tr>
        <tr><th>• Density</th><td>42.6</td></tr>
        <tr><th>Postal code</th><td><style>.plainlist{}</style><ul><li>A-6691</li><li>D-87491</li></ul></td></tr>
        <tr><th>Area code</th><td>05676</td></tr>
        </table>
        """;
    private const string Telephone = """
        <h1>Telephone numbers in Austria</h1><table class="infobox">
        <tr><th>Country</th><td>Austria</td></tr>
        <tr><th>Country code</th><td>+43</td></tr>
        <tr><th>Long-distance</th><td>0</td></tr></table>
        """;

    [Fact]
    public void ExtractsMunicipalityPopulationYearAndRemovesDomesticTrunkZero()
    {
        var place = WikipediaEnclaveClient.ParsePlace(Article, Reference);

        place.Population.Should().Be(301);
        place.PopulationYear.Should().Be(2018);
        place.PopulationGeography.Should().Be("municipality: Jungholz (AT; Wikipedia)");
        place.AreaCode.Should().Be("5676");
        WikipediaEnclaveClient.ParseCountryCallingCode(Telephone, "Austria").Should().Be("+43");
    }

    [Theory]
    [InlineData("Jungholz</span>", "Jungholtz</span>")]
    [InlineData("<td>Austria</td>", "<td>Germany</td>")]
    [InlineData("D-87491", "D-87498")]
    [InlineData("A-6691", "A-6692")]
    [InlineData("region:AT-7", "region:DE-BY")]
    [InlineData("(2018-01-01)", "")]
    [InlineData("301<sup>", "unknown<sup>")]
    [InlineData("05676", "05676 / 08365")]
    public void RejectsUnverifiedIdentityOrInvalidEvidence(string original, string replacement)
    {
        var action = () => WikipediaEnclaveClient.ParsePlace(Article.Replace(original, replacement), Reference);

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void AcceptsZeroPopulationWithoutUsingAreaOrDensity()
    {
        WikipediaEnclaveClient.ParsePlace(Article.Replace("301<sup>", "0<sup>"), Reference)
            .Population.Should().Be(0);
    }

    [Fact]
    public void AcceptsEncodedGeographicRegionParameters()
    {
        WikipediaEnclaveClient.ParsePlace(Article.Replace("region:AT-7", "region%3AAT-7"), Reference)
            .Population.Should().Be(301);
    }

    [Theory]
    [InlineData("+43", "43")]
    [InlineData("<td>Austria</td>", "<td>Germany</td>")]
    [InlineData("<td>0</td>", "<td>1</td>")]
    public void RejectsInvalidTelephoneCountryCodeOrTrunkPrefix(string original, string replacement)
    {
        var action = () => WikipediaEnclaveClient.ParseCountryCallingCode(
            Telephone.Replace(original, replacement), "Austria");

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public async Task CachesBothVerifiedReferencesWithSeparateProvenance()
    {
        var cache = Path.Combine(Path.GetTempPath(), "WikipediaEnclaveTests-" + Guid.NewGuid());
        var handler = new StubHandler();
        try
        {
            using var http = new HttpClient(handler);
            var client = new WikipediaEnclaveClient(http);
            var first = await client.FindAsync(Reference, cache, false, CancellationToken.None);
            var cached = await client.FindAsync(Reference, cache, false, CancellationToken.None);

            cached.Should().BeEquivalentTo(first);
            first.Place.Population.Should().Be(301);
            first.CountryCallingCode.Should().Be("+43");
            first.ContentSha256.Should().NotBe(first.TelephoneContentSha256);
            handler.Requests.Should().Be(2);
        }
        finally
        {
            if (Directory.Exists(cache))
            {
                foreach (var file in Directory.GetFiles(cache)) File.Delete(file);
                Directory.Delete(cache);
            }
        }
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        public int Requests { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(request.RequestUri == Reference.ArticleUrl ? Article : Telephone)
            });
        }
    }
}
