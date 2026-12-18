using FluentAssertions;
using PostalCodes.SqlServer;
using System.Net;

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
