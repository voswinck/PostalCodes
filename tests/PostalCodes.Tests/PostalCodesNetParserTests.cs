using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class PostalCodesNetParserTests
{
    private static readonly Uri Url = new("https://postal-codes.net/codes/germany/01054/");
    private const string Html = """
        <html><head><link rel="canonical" href="https://postal-codes.net/codes/germany/01054/"></head>
        <body><h1>01054 Postcode</h1><dl class="stats">
        <div class="stat"><dt>Municipality</dt><dd>Dresden</dd></div>
        <div class="stat"><dt>Residents</dt><dd>13,172</dd></div>
        <div class="stat"><dt>District population</dt><dd>564,904</dd></div>
        </dl><p class="srcnote">Residents are Zensus 2022 grid estimates assigned to the nearest postal code centre.</p></body></html>
        """;

    [Fact]
    public void ExtractsMunicipalityAndResidentsNotDistrictPopulation()
    {
        var place = PostalCodesNetParser.Parse(Html, Url, "01054");

        place.Should().BeEquivalentTo(new PostalCodesNetPlace(
            "Dresden", 13172, 2022,
            "postcode estimate: Zensus 2022 grid assigned to nearest postal-code centre"));
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("123456", 123456)]
    [InlineData("1 234", 1234)]
    [InlineData("1\u00a0234", 1234)]
    public void AcceptsIntegerResidentsAndGroupedThousands(string residents, long population)
    {
        PostalCodesNetParser.Parse(Html.Replace("13,172", residents), Url, "01054")!
            .Residents.Should().Be(population);
    }

    [Theory]
    [InlineData("13.5")]
    [InlineData("-1")]
    [InlineData("13,17")]
    [InlineData("999999999999999999999999999")]
    public void RejectsInvalidOrOverflowingResidents(string residents)
    {
        var action = () => PostalCodesNetParser.Parse(Html.Replace("13,172", residents), Url, "01054");

        action.Should().Throw<InvalidDataException>();
    }

    [Theory]
    [InlineData("Municipality")]
    public void LeavesMissingRequiredStatsUnmatched(string missingLabel)
    {
        PostalCodesNetParser.Parse(Html.Replace($"<dt>{missingLabel}</dt>", "<dt>Other</dt>"), Url, "01054")
            .Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("-")]
    [InlineData("N/A")]
    public void FallsBackToDistrictPopulationWhenResidentsUnavailable(string residents)
    {
        var html = Html.Replace("13,172", residents).Replace("</dl>",
            "<div class='stat'><dt>District</dt><dd>Dresden</dd></div></dl>")
            + "<table class='ziptab'><tr><th>District population</th>"
            + "<td>564,904<span class='vs'>2024-12-31</span></td></tr></table>";

        var place = PostalCodesNetParser.Parse(html, Url, "01054");

        place!.Residents.Should().BeNull();
        place.DistrictPopulation.Should().Be(564904);
        place.PopulationYear.Should().Be(2024);
        place.PopulationGeography.Should().Contain("district population: Dresden").And.Contain("not postcode population");
    }

    [Fact]
    public void ResolvesBerlinDistrictPopulationWhenResidentsLabelAbsent()
    {
        var html = Html.Replace("01054", "10850").Replace("Dresden", "Berlin")
            .Replace("<div class=\"stat\"><dt>Residents</dt><dd>13,172</dd></div>", "")
            .Replace("564,904", "3,913,644");

        var place = PostalCodesNetParser.Parse(html,
            new Uri("https://postal-codes.net/codes/germany/10850/"), "10850");

        place!.Municipality.Should().Be("Berlin");
        place.Residents.Should().BeNull();
        place.DistrictPopulation.Should().Be(3913644);
        place.PopulationYear.Should().BeNull();
        place.PopulationGeography.Should().Contain("district population");
    }

    [Fact]
    public void MissingResidentsAndDistrictPopulationRemainUnmatched()
    {
        var html = Html.Replace("<dt>Residents</dt>", "<dt>Other</dt>")
            .Replace("<dt>District population</dt>", "<dt>Another</dt>");

        PostalCodesNetParser.Parse(html, Url, "01054").Should().BeNull();
    }

    [Fact]
    public void DistrictDateMustBelongToTheSamePopulationValue()
    {
        var html = Html.Replace("<dt>Residents</dt>", "<dt>Other</dt>")
            + "<table class='ziptab'><tr><th>District population</th>"
            + "<td>999<span class='vs'>2024-12-31</span></td></tr></table>";

        PostalCodesNetParser.Parse(html, Url, "01054")!.PopulationYear.Should().BeNull();
    }

    [Fact]
    public void InvalidDistrictPopulationFailsExplicitly()
    {
        var html = Html.Replace("<dt>Residents</dt>", "<dt>Other</dt>")
            .Replace("564,904", "564.9");

        var action = () => PostalCodesNetParser.Parse(html, Url, "01054");

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void RejectsConflictingDistrictPopulationYears()
    {
        var html = Html.Replace("<dt>Residents</dt>", "<dt>Other</dt>")
            + "<table class='ziptab'><tr><th>District population</th>"
            + "<td>564,904<span class='vs'>2024-12-31</span></td></tr>"
            + "<tr><th>District population</th><td>564,904<span class='vs'>2025-12-31</span></td></tr></table>";

        var action = () => PostalCodesNetParser.Parse(html, Url, "01054");

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void DecodesHtmlEntitiesAndDoesNotInventPopulationYear()
    {
        var html = Html.Replace("Dresden", "M&#252;nchen &amp; Ort").Replace("Zensus 2022", "Unknown census");

        var place = PostalCodesNetParser.Parse(html, Url, "01054");

        place!.Municipality.Should().Be("M\u00fcnchen & Ort");
        place.PopulationYear.Should().BeNull();
        place.PopulationGeography.Should().Contain("unspecified");
    }

    [Theory]
    [InlineData("01055 Postcode", "https://postal-codes.net/codes/germany/01054/")]
    [InlineData("01054 Postcode", "https://postal-codes.net/codes/germany/01055/")]
    [InlineData("01054 Postcode", "https://postal-codes.net/codes/france/01054/")]
    public void RejectsPagesForAnotherPostcodeOrCountry(string heading, string canonical)
    {
        var html = Html.Replace("01054 Postcode", heading).Replace(Url.AbsoluteUri, canonical);

        var action = () => PostalCodesNetParser.Parse(html, Url, "01054");

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void RejectsConflictingMunicipalityStats()
    {
        var html = Html.Replace("</dl>",
            "<div class='stat'><dt>Municipality</dt><dd>Other city</dd></div></dl>");

        var action = () => PostalCodesNetParser.Parse(html, Url, "01054");

        action.Should().Throw<InvalidDataException>();
    }
}
