using FluentAssertions;
using PostalCodes.SqlServer;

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

    [Theory]
    [InlineData("https://en.wikipedia.org/wiki/Bell_Ville", true, "Bell Ville")]
    [InlineData("https://en.wikipedia.org/wiki/K%C3%B6ln", true, "Köln")]
    [InlineData("https://en.wikipedia.org.evil.example/wiki/Bell_Ville", false, "")]
    [InlineData("https://en.wikipedia.org/wiki/Bell_Ville?oldid=1", false, "")]
    [InlineData("https://en.wikipedia.org/wiki/A%7CB", false, "")]
    public void AcceptsOnlyUnambiguousEnglishWikipediaUrls(string url, bool accepted, string title)
    {
        WikipediaArticleReviewScanner.TryArticleTitle(url, out var actual).Should().Be(accepted);
        actual.Should().Be(title);
    }
}
