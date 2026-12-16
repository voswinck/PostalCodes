using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class UkTelephoneDirectoryTests
{
    [Theory]
    [InlineData("020", "20")]
    [InlineData("+44 (0) 113", "113")]
    [InlineData("0044 1224", "1224")]
    [InlineData("023 8", "23")]
    [InlineData("028 90", "28")]
    [InlineData("013873", "13873")]
    public void NormalizesGeographicCodesWithoutSubscriberPrefixes(string raw, string expected) =>
        UkTelephoneDirectory.NormalizeCode(raw).Should().Be(expected);

    [Theory]
    [InlineData("07700")]
    [InlineData("0800")]
    [InlineData("+353 1")]
    [InlineData("02012345678")]
    public void RejectsNonGeographicAndFullPhoneNumbers(string raw) =>
        FluentActions.Invoking(() => UkTelephoneDirectory.NormalizeCode(raw)).Should().Throw<InvalidDataException>();

    [Fact]
    public void ParsesQuotedPlacesAndSeparatesCrownDependencies()
    {
        var places = UkTelephoneDirectory.ParseDoogalCsv(
            """
            Phone Code,Area,Example,Latitude,Longitude
            01229,"Barrow-in-Furness, Millom",example,54.1,-3.2
            01481,Guernsey,example,49.46,-2.58
            023 9,Portsmouth,example,50.8,-1.06
            """);
        places[0].Name.Should().Be("Barrow-in-Furness, Millom");
        places[1].CountryIso.Should().Be("GG");
        places[2].AreaCode.Should().Be("23");
    }

    [Fact]
    public void IgnoresHistoricalCodesAndUnsafeArticleLinks()
    {
        var places = UkTelephoneDirectory.ParseWikipedia(
            """
            <table class="wikitable"><tr><th>Short codes</th></tr>
            <tr><td>020</td><td><a href="/wiki/London">London</a><sup>[1]</sup> (previously 0171)</td>
            <td>0171</td><td>unused (was Inner London)</td>
            <td>0113</td><td><a href="https://elsewhere.test/wiki/Leeds">Leeds</a></td></tr></table>
            <table class="wikitable"><tr><th>Long codes</th></tr><tr><td><ul>
            <li>01200 &#8212; <a href="/wiki/Clitheroe">Clitheroe</a> (CO0)</li>
            <li><span>01201</span> &#8212; <span>unused</span></li>
            <li>01210 &#8211; 01219</li>
            <li>01410 &#8212; See 0141 &#8212; Glasgow (G1)</li>
            </ul></td></tr></table>
            <table class="wikitable"><tr><th>Historic codes</th></tr><tr><td>01203</td><td>Coventry</td></tr></table>
            """);
        places.Select(p => p.AreaCode).Should().Equal("20", "113", "1200");
        places[0].Name.Should().Be("London");
        places[0].ArticleUrl.Should().Be("https://en.wikipedia.org/wiki/London");
        places[1].ArticleUrl.Should().BeNull();
    }

    [Fact]
    public void ParsesOnlyGeographicCarrierRowsAndDeduplicatesCities()
    {
        const string row = "<tr><td>Region</td><td>Leeds</td><td>000</td><td>999</td><td>Carrier</td><td>G</td></tr>";
        var places = UkTelephoneDirectory.ParseAreaCodeBase(
            "<h1>National Destination Code:113</h1><table><tr><th>Number Type</th></tr>" + row + row
            + "<tr><td>Region</td><td>Mobile</td><td>000</td><td>999</td><td>C</td><td>M</td></tr></table>", "113");
        places.Should().ContainSingle().Which.Name.Should().Be("Leeds");
    }

    [Fact]
    public void ReadsAllNorthernIrelandRegionalTables()
    {
        var places = UkTelephoneDirectory.ParseAreaCodeBase(
            """
            <h1>National Destination Code:28</h1>
            <table><tr><th>Number Type</th></tr>
            <tr><td></td><td>Northern Ireland National Dialling</td><td>10040000</td><td>10049999</td><td>BT</td><td>G</td></tr>
            </table>
            <table><tr><th>Number Type</th></tr>
            <tr><td>Antrim</td><td>Belfast</td><td>90000000</td><td>90000999</td><td>BT</td><td>G</td></tr>
            </table>
            """, "28");
        places.Select(p => p.Name).Should().Equal("Northern Ireland National Dialling", "Belfast");
        places.Should().OnlyContain(p => p.AreaCode == "28" && p.CountryIso == "GB");
    }

    [Fact]
    public void RejectsUnexpectedSourceResponsesAndInvalidCoordinates()
    {
        FluentActions.Invoking(() => UkTelephoneDirectory.ParseDoogalCsv("<html>challenge</html>"))
            .Should().Throw<InvalidDataException>();
        FluentActions.Invoking(() => UkTelephoneDirectory.ParseAreaCodeBase("<h1>Denied</h1>", "113"))
            .Should().Throw<InvalidDataException>();
        FluentActions.Invoking(() => UkTelephoneDirectory.ParseWikipediaCoordinates("<span class='geo'>NaN; -1</span>"))
            .Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void ReadsDecimalTownCoordinatesAndReportsMissing()
    {
        UkTelephoneDirectory.ParseWikipediaCoordinates("<span class='geo'>54.58; -2.49</span>")
            .Should().Be((54.58, -2.49));
        UkTelephoneDirectory.ParseWikipediaCoordinates("<html>No location</html>").Should().BeNull();
    }

    [Theory]
    [InlineData("Lancaster", "Cumbria", false)]
    [InlineData("Barrow-in-Furness, Millom", "Millom", true)]
    [InlineData("Appleby", "Appleby-in-Westmorland", true)]
    [InlineData("Isle of Mull - Craignure", "Craignure", true)]
    public void DoesNotUseAnAdministrativeRegionAsTheDirectoryTown(string directory, string wiki, bool expected) =>
        UkTelephoneDirectory.SameLocality(directory, wiki).Should().Be(expected);

    [Fact]
    public void NearestUsesGreatCircleDistanceAndDistinctRunnerUpCode()
    {
        var matcher = new UkTelephoneNearestMatcher([
            new("GB", "20", "London", 51.5, -0.1),
            new("GB", "20", "London second point", 51.501, -0.1),
            new("GB", "1689", "Orpington", 51.37, 0.09)
        ]);
        var match = matcher.Find("GB", "SW1A1AA", 51.5005, -0.1)!;
        match.Place.AreaCode.Should().Be("20");
        match.DistanceKm.Should().BeInRange(0.05, 0.06);
        match.SecondCodeDistanceKm.Should().BeGreaterThan(10);
        match.SecondAreaCode.Should().Be("1689");
        match.Ambiguous.Should().BeFalse();
    }

    [Fact]
    public void EnforcesCountryAndNorthernIrelandGates()
    {
        var matcher = new UkTelephoneNearestMatcher([
            new("GB", "28", "Northern Ireland", 54.6, -6.0),
            new("GB", "1776", "Stranraer", 54.9, -5.0),
            new("IM", "1624", "Isle of Man", 54.2, -4.5)
        ]);
        matcher.Find("GB", "DG90AA", 54.2, -4.5)!.Place.AreaCode.Should().Be("1776");
        matcher.Find("GB", "BT11AA", 54.9, -5.0)!.Place.AreaCode.Should().Be("28");
        matcher.Find("IM", "IM11AA", 54.2, -4.5)!.Place.AreaCode.Should().Be("1624");
        matcher.Find("JE", "JE11AA", 49.2, -2.1).Should().BeNull();
    }

    [Fact]
    public void KeepsDistantAndAmbiguousEstimatesExplicitlyFlagged()
    {
        var matcher = new UkTelephoneNearestMatcher([
            new("GB", "113", "A", 54, -2.01),
            new("GB", "114", "B", 54, -1.99)
        ]);
        var match = matcher.Find("GB", "AB101AA", 57, -2)!;
        match.Distant.Should().BeTrue();
        match.Ambiguous.Should().BeTrue();
    }
}
