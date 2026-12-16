using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class GbWikipediaLocalitiesTests
{
    [Fact]
    public void AreaReferences_AreCoarseAndExcludeExternalOrNamespaceLinks()
    {
        var (areas, articles) = GbWikipediaLocalities.ParseAreas("""
            <table class="wikitable">
            <tr><th>Postcode area</th><th>Area name</th></tr>
            <tr><td><a href="/wiki/AB_postcode_area">AB</a><sup>1</sup></td>
            <td><a href="/wiki/Aberdeen">Aberdeen</a><a href="https://external.test/city">Outside</a>
            <a href="/wiki/File:map.png">Map</a></td></tr>
            <tr><td><a href="/wiki/GY_postcode_area">GY</a></td><td>Guernsey</td></tr>
            </table>
            """);
        areas.Select(area => (area.Area, area.CountryIso)).Should().Equal(("AB", "GB"), ("GY", "GG"));
        articles.Should().ContainSingle().Which.Url.Should().Be("https://en.wikipedia.org/wiki/Aberdeen");
    }

    [Fact]
    public void PostTownReferences_KeepCompleteRowspanRowsWithoutScrapingUnrelatedCoverage()
    {
        var towns = GbWikipediaLocalities.ParsePostTowns("""
            <table class="wikitable"><tr><th>Postcode district</th><th>Post town</th><th>Coverage</th></tr>
            <tr><td>AB1</td><td rowspan="2"><a href="/wiki/Aberdeen">ABERDEEN</a></td>
            <td><a href="/wiki/Other_place">Village</a></td></tr>
            <tr><td>AB2</td><td><a href="/wiki/Another_place">Another village</a></td></tr></table>
            """);
        towns.Should().ContainSingle().Which.Url.Should().EndWith("/Aberdeen");
    }

    [Fact]
    public void PostTownReferences_HandleRowspansInUnrelatedAuthorityColumns()
    {
        var towns = GbWikipediaLocalities.ParsePostTowns("""
            <table class="wikitable"><tr><th>Postcode district</th><th>Post town</th><th>Coverage</th><th>Authority</th></tr>
            <tr><td>AB10</td><td><a href="/wiki/Aberdeen">Aberdeen</a></td><td>Centre</td><td rowspan="2">County</td></tr>
            <tr><td>AB39</td><td><a href="/wiki/Stonehaven">Stonehaven</a></td><td>Coast</td></tr></table>
            """);
        towns.Select(town => town.Name).Should().Equal("Aberdeen", "Stonehaven");
    }

    [Fact]
    public void PostTownReferences_FindMatchingCoverageLinksForUnlinkedPostalTownNames()
    {
        var towns = GbWikipediaLocalities.ParsePostTowns("""
            <table class="wikitable"><tr><th>Postcode district</th><th>Post town</th><th>Coverage</th></tr>
            <tr><td>AB13</td><td>MILLTIMBER</td>
            <td><a href="/wiki/Milltimber">Milltimber</a><a href="/wiki/Other_place">Other place</a></td></tr></table>
            """);
        towns.Should().ContainSingle().Which.Name.Should().Be("Milltimber");
    }

    [Fact]
    public void InfoboxParsing_RetainsPopulationScopeAndYearAndDoesNotUseDensity()
    {
        var place = GbWikipediaLocalities.ParsePlace("""
            <h1>Example City</h1><table class="infobox">
            <tr><td class="infobox-subheader">City and council area</td></tr>
            <tr><th>Country</th><td>Scotland</td></tr>
            <tr><th colspan="2">Area</th></tr><tr><th>• Total</th><td>186</td></tr>
            <tr><th colspan="2">Population (2021)</th></tr>
            <tr><th>• Total</th><td>123,456<sup>99</sup></td></tr>
            <tr><th>• Urban</th><td>98,765</td></tr><tr><th>Population density</th><td>3000</td></tr>
            <tr><th>ISO 3166 code</th><td>GB-ABE</td></tr>
            <tr><th>GSS code</th><td>S12000033</td></tr></table>
            """, new("Example City", "https://en.wikipedia.org/wiki/Example_City"));
        place.Population.Should().Be(123456);
        place.PopulationYear.Should().Be(2021);
        place.PopulationGeography.Should().Be("City and council area / Total");
        place.GssCode.Should().Be("S12000033");
        place.IsoCode.Should().Be("GB-ABE");
        place.NationIso.Should().Be("GB-SCT");
        place.InfoboxEvidence.Should().Contain("Urban").And.Contain("98,765").And.NotContain("123,45699");
    }

    [Fact]
    public void InfoboxParsing_DoesNotInventMissingOrAmbiguousGssAndIsoCodes()
    {
        var place = GbWikipediaLocalities.ParsePlace("""
            <table class="infobox"><tr><th>GSS code</th><td>E08000001, E08000002</td></tr>
            <tr><th>ISO 3166 code</th><td>GB-AAA / GB-BBB</td></tr>
            <tr><th>Population</th><td>10,000</td></tr></table>
            """, new("Town", "https://en.wikipedia.org/wiki/Town"));
        place.GssCode.Should().BeNull();
        place.IsoCode.Should().BeNull();
        place.PopulationYear.Should().BeNull();
    }

    [Fact]
    public void IsoDirectoryCode_TakesPrecedenceOverConflictingTownInfoboxWithExplicitEvidence()
    {
        var place = GbWikipediaLocalities.ParsePlace(
            """<table class="infobox"><tr><th>ISO 3166 code</th><td>GB-BFD</td></tr></table>""",
            new("Bradford", "https://en.wikipedia.org/wiki/City_of_Bradford", "GB-BRD", "GB-ENG"));
        place.IsoCode.Should().Be("GB-BRD");
        place.IsoWarning.Should().Contain("GB-BFD");
        place.InfoboxEvidence.Should().Contain("GB-BFD");
    }

    [Fact]
    public void IsoDirectoryParsing_RetainsSpecificCodeAndNationForLinkedAdministrativeArticles()
    {
        var references = GbWikipediaLocalities.ParseIsoSubdivisions("""
            <table class="wikitable"><tr><td>GB-ABE</td><td><a href="/wiki/Aberdeen">Aberdeen City</a></td>
            <td>Council area</td><td> SCT </td></tr></table>
            """);
        references.Should().ContainSingle().Which.Should().Be(
            new GbWikipediaArticle("Aberdeen City", "https://en.wikipedia.org/wiki/Aberdeen", "GB-ABE", "GB-SCT"));
    }
}
