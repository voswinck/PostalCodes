using FluentAssertions;
using PostalCodes.SqlServer;
using System.Net;
using System.Text.Json;

namespace PostalCodes.Tests;

public class WikipediaArticleReviewScannerTests
{
    [Fact]
    public void ExtractsOnlySimpleInfoboxFieldsWithoutConfusingNestedTemplatesOrLinks()
    {
        const string text = """
            <!-- {{Infobox settlement | postal_code = 99999 }} -->
            {{Infobox settlement
             | name = Bell Ville
             | subdivision_name = Argentina
             | postal_code = X2550
             | area_code = 3537
             | nested = {{other | postal_code = 12345}}
             | native_name = [[Bell|other]]
             | population_total = 12345
            }}
            {{other | postcode = 77777}}
            """;

        var fields = WikipediaInfoboxFields.Extract(text);

        fields.Should().Contain("name", "Bell Ville")
            .And.Contain("postal_code", "X2550")
            .And.Contain("area_code", "3537")
            .And.Contain("subdivision_name", "Argentina");
        fields.Should().NotContainKey("native_name")
            .And.NotContainKey("population_total")
            .And.NotContainKey("postcode");
    }

    [Fact]
    public void RejectsDuplicateFieldsAndUnterminatedInfoboxes()
    {
        WikipediaInfoboxFields.Extract("{{Infobox settlement | postal_code=1 | postal_code=2 | postal_code=3}}")
            .Should().NotContainKey("postal_code");
        WikipediaInfoboxFields.Extract("{{Infobox settlement | postal_code={{unknown}} | postal_code=2}}")
            .Should().NotContainKey("postal_code");
        WikipediaInfoboxFields.Extract("{{Infobox settlement | postal_code=12345")
            .Should().BeEmpty();
    }

    [Fact]
    public void ReadsSimpleLocalLanguageFieldsAndRejectsConflictingAliases()
    {
        WikipediaInfoboxFields.Extract("{{Infobox commune | code postal = 75001 | vorwahl = 30}}")
            .Should().Contain("postal_code", "75001").And.Contain("area_code", "30");
        WikipediaInfoboxFields.Extract("{{Infobox Ort | plz = 12345 | postal_code = 54321}}")
            .Should().NotContainKey("postal_code");
    }

    [Fact]
    public async Task FetchesLocalLanguageArticlesOnlyFromTheRequestedEdition()
    {
        Uri? requested = null;
        using var http = new HttpClient(new StubHandler(request =>
        {
            requested = request.RequestUri;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    {"query":{"pages":[{"pageid":1,"title":"Paris","revisions":[
                    {"revid":11,"slots":{"main":{"content":"{{Infobox commune|code postal=75001}}"}}}]}]}}
                    """)
            };
        }));
        var scanner = new WikipediaArticleReviewScanner(http, "Server=unused");
        var pages = await scanner.FetchPagesAsync(
            ["https://fr.wikipedia.org/wiki/Paris"], "fr", CancellationToken.None);
        requested!.Host.Should().Be("fr.wikipedia.org");
        pages.Values.Single().Fields.Should().Contain("postal_code", "75001");
        Func<Task> wrongHost = async () => await scanner.FetchPagesAsync(
            ["https://en.wikipedia.org/wiki/Paris"], "fr", CancellationToken.None);
        await wrongHost.Should().ThrowAsync<InvalidDataException>();
    }

    [Theory]
    [InlineData("http://www.wikidata.org/entity/Q123", true)]
    [InlineData("https://www.wikidata.org/entity/Q123", true)]
    [InlineData("https://www.wikidata.org.evil.example/entity/Q123", false)]
    [InlineData("https://www.wikidata.org:8443/entity/Q123", false)]
    [InlineData("https://www.wikidata.org/entity/Q123?x=1", false)]
    [InlineData("https://www.wikidata.org/entity/Q0", false)]
    public void AcceptsOnlyExactWikidataEntityUrls(string url, bool accepted)
    {
        WikipediaLocalityDiscoveryScanner.TryEntityId(url, out _).Should().Be(accepted);
    }

    [Theory]
    [InlineData("https://fr.wikipedia.org/wiki/Paris", true, "fr")]
    [InlineData("https://ja.wikipedia.org/wiki/%E6%9D%B1%E4%BA%AC", true, "ja")]
    [InlineData("https://fr.wikipedia.org.evil.example/wiki/Paris", false, "")]
    [InlineData("https://fr.wikipedia.org:8443/wiki/Paris", false, "")]
    [InlineData("https://fr.wikipedia.org/wiki/Paris?oldid=1", false, "")]
    public void IdentifiesOnlyExactWikipediaArticleUrls(string url, bool accepted, string language)
    {
        WikipediaLocalityDiscoveryScanner.TryWikipediaUrl(url, out var actual).Should().Be(accepted);
        actual.Should().Be(language);
    }

    [Theory]
    [InlineData("P374", "2A004", true)]
    [InlineData("P374", "75056", true)]
    [InlineData("P374", "75056\"", false)]
    [InlineData("P1566", "8441167", true)]
    [InlineData("P1566", "1\" } ?item ?p ?o", false)]
    [InlineData("P1566", "0", false)]
    [InlineData("P31", "8441167", false)]
    public void RestrictsIdentifierQueriesToSupportedValidKeys(string kind, string value, bool valid)
    {
        WikipediaLocalityDiscoveryScanner.IsIdentifier(kind, value).Should().Be(valid);
    }

    [Fact]
    public void KeepsOnlyRequestedArticleEditionsWithWikidataRevision()
    {
        using var document = JsonDocument.Parse("""
            {"entities":{"Q42":{"lastrevid":123,"sitelinks":{
              "enwiki":{"title":"Douglas Adams"},"frwiki":{"title":"Douglas Adams"},
              "frwikivoyage":{"title":"Douglas Adams"},"dewiki":{"title":"Douglas Adams"}}}}}
            """);
        var result = WikipediaLocalityDiscoveryScanner.ParseEntities(
            document.RootElement, ["Q42"], ["en", "fr"]);
        result["Q42"].Revision.Should().Be(123);
        result["Q42"].Links.Select(link => link.Language).Should().Equal("en", "fr");
        result["Q42"].Links[1].Url.Should().Be("https://fr.wikipedia.org/wiki/Douglas_Adams");
    }

    [Fact]
    public void MapsNorwegianBokmalLocaleToTheWikipediaSiteCode()
    {
        WikipediaLocalityDiscoveryScanner.LanguagesForCountry("NO")
            .Should().Contain("no").And.Contain("nn");
    }

    [Fact]
    public async Task IsolatesMissingEntitiesWithoutLosingValidOnes()
    {
        using var http = new HttpClient(new StubHandler(request =>
        {
            var query = Uri.UnescapeDataString(request.RequestUri!.Query);
            var json = query.Contains("Q999")
                ? """{"error":{"code":"no-such-entity","info":"Missing item"}}"""
                : """{"entities":{"Q42":{"lastrevid":123,"sitelinks":{"frwiki":{"title":"Paris"}}}}}""";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) };
        }));
        var scanner = new WikipediaLocalityDiscoveryScanner(http, "Server=unused");
        var entities = await scanner.FetchEntitiesAsync(["Q42", "Q999"], ["fr"], CancellationToken.None);
        entities["Q42"].Status.Should().Be("retrieved");
        entities["Q999"].Status.Should().Be("missing-or-invalid");
    }

    [Fact]
    public void DiscoveryBatchRequiresItsCompleteMatchingInput()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(path,
            [
                """{"type":"batch","hash":"abc","identifiers":1}""",
                """{"type":"candidate"}""",
                """{"type":"complete","hash":"abc","identifiers":1}"""
            ]);
            WikipediaLocalityDiscoveryScanner.ValidateBatch(path, "abc");
            Action mismatch = () => WikipediaLocalityDiscoveryScanner.ValidateBatch(path, "other");
            mismatch.Should().Throw<InvalidDataException>();
            File.WriteAllLines(path,
            [
                """{"type":"batch","hash":"abc","identifiers":1}""",
                """{"type":"complete","hash":"abc","identifiers":1}"""
            ]);
            Action incomplete = () => WikipediaLocalityDiscoveryScanner.ValidateBatch(path, "abc");
            incomplete.Should().Throw<InvalidDataException>();
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ComparesNamesAndCoordinatesWithoutClaimingIdentity()
    {
        WikipediaArticleReviewScanner.NameAgreement("Córdoba", "Cordoba (Argentina)", [])
            .Should().Be("exact-normalized");
        WikipediaArticleReviewScanner.NameAgreement("A hotel", "Cordoba (Argentina)", [])
            .Should().Be("different-or-unavailable");
        WikipediaArticleReviewScanner.DistanceKm(-32m, -64m, -32m, -64m).Should().Be(0);
        WikipediaArticleReviewScanner.DistanceKm(null, -64m, -32m, -64m).Should().BeNull();
    }

    [Fact]
    public void ResumeRequiresACompleteCountryFileWithMatchingCounts()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(path,
            [
                """{"type":"scan","country":"CV","candidateArticles":1}""",
                """{"type":"article","country":"CV"}""",
                """{"type":"complete","country":"CV","articles":1}"""
            ]);
            WikipediaArticleReviewScanner.ValidateCompletedFile(path, "CV");
            File.WriteAllLines(path,
            [
                """{"type":"scan","country":"CV","candidateArticles":1}""",
                """{"type":"complete","country":"CV","articles":1}"""
            ]);
            Action invalid = () => WikipediaArticleReviewScanner.ValidateCompletedFile(path, "CV");
            invalid.Should().Throw<InvalidDataException>();
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task ResolvesApiRedirectsAndKeepsRevisionAndArticleEvidence()
    {
        using var http = new HttpClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
                {"query":{"redirects":[{"from":"Old Name","to":"New Name"}],"pages":[
                  {"pageid":42,"title":"New Name","pageprops":{"wikibase_item":"Q42"},
                   "revisions":[{"revid":123,"slots":{"main":{"content":"{{Infobox settlement|postal_code=12345}}"}}}]}
                ]}}
                """)
        }));
        var scanner = new WikipediaArticleReviewScanner(http, "Server=unused");
        var pages = await scanner.FetchPagesAsync(
            ["https://en.wikipedia.org/wiki/Old_Name"], CancellationToken.None);

        var page = pages["https://en.wikipedia.org/wiki/Old_Name"];
        page.Title.Should().Be("New Name");
        page.RevisionId.Should().Be(123);
        page.WikidataItem.Should().Be("Q42");
        page.Fields.Should().Contain("postal_code", "12345");
    }

    [Fact]
    public async Task ReportsApiErrorsRatherThanTreatingThemAsEmptyResults()
    {
        using var http = new HttpClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"error":{"code":"badvalue","info":"Invalid query"}}""")
        }));
        var scanner = new WikipediaArticleReviewScanner(http, "Server=unused");
        Func<Task> fetch = async () => await scanner.FetchPagesAsync(
            ["https://en.wikipedia.org/wiki/Test"], CancellationToken.None);
        await fetch.Should().ThrowAsync<InvalidOperationException>().WithMessage("*badvalue*");
    }

    [Fact]
    public async Task SplitsAPartialBatchInsteadOfDiscardingUnreturnedArticles()
    {
        var call = 0;
        using var http = new HttpClient(new StubHandler(_ =>
        {
            call++;
            var json = call switch
            {
                1 => """{"continue":{"rvcontinue":"more"},"query":{"pages":[]}}""",
                2 => """{"query":{"pages":[{"pageid":1,"title":"First","revisions":[{"revid":11,"slots":{"main":{"content":"{{Infobox settlement|name=First}}"}}}]}]}}""",
                _ => """{"query":{"pages":[{"pageid":2,"title":"Second","revisions":[{"revid":22,"slots":{"main":{"content":"{{Infobox settlement|name=Second}}"}}}]}]}}"""
            };
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) };
        }));
        var scanner = new WikipediaArticleReviewScanner(http, "Server=unused");
        var pages = await scanner.FetchPagesAsync(
            ["https://en.wikipedia.org/wiki/First", "https://en.wikipedia.org/wiki/Second"],
            CancellationToken.None);

        pages.Values.Select(page => page.Title).Should().BeEquivalentTo("First", "Second");
        call.Should().Be(3);
    }

    [Fact]
    public async Task RetriesRateLimitedRequests()
    {
        var call = 0;
        using var http = new HttpClient(new StubHandler(_ =>
        {
            call++;
            if (call == 1)
            {
                var limited = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
                limited.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.Zero);
                return limited;
            }
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    {"query":{"pages":[{"pageid":1,"title":"Test","revisions":[
                    {"revid":11,"slots":{"main":{"content":"{{Infobox settlement|name=Test}}"}}}]}]}}
                    """)
            };
        }));
        var scanner = new WikipediaArticleReviewScanner(http, "Server=unused");
        var pages = await scanner.FetchPagesAsync(
            ["https://en.wikipedia.org/wiki/Test"], CancellationToken.None);
        pages.Values.Single().RevisionId.Should().Be(11);
        call.Should().Be(2);
    }

    [Theory]
    [InlineData("https://en.wikipedia.org/wiki/Bell_Ville", true, "Bell Ville")]
    [InlineData("https://en.wikipedia.org/wiki/K%C3%B6ln", true, "Köln")]
    [InlineData("https://en.wikipedia.org.evil.example/wiki/Bell_Ville", false, "")]
    [InlineData("https://en.wikipedia.org:8443/wiki/Bell_Ville", false, "")]
    [InlineData("https://user@en.wikipedia.org/wiki/Bell_Ville", false, "")]
    [InlineData("https://en.wikipedia.org/wiki/Bell_Ville?oldid=1", false, "")]
    [InlineData("https://en.wikipedia.org/wiki/A%7CB", false, "")]
    public void AcceptsOnlyUnambiguousEnglishWikipediaUrls(string url, bool accepted, string title)
    {
        WikipediaArticleReviewScanner.TryArticleTitle(url, out var actual).Should().Be(accepted);
        actual.Should().Be(title);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(response(request));
    }
}
