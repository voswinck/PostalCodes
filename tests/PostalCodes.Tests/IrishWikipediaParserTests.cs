using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class IrishWikipediaParserTests
{
    [Fact]
    public void ReadsAllTownsPerRoutingKeyAndTheirArticleLinks()
    {
        const string html = """
            <table class="wikitable"><tr><th>Routing key</th><th>Post town</th><th>Post county</th></tr>
            <tr><td>A92</td><td><a href="/wiki/Ardee">Ardee</a></td><td>Louth</td></tr>
            <tr><td>A92</td><td><a href="/wiki/Drogheda">Drogheda</a><sup>[1]</sup></td><td>Louth</td></tr>
            </table>
            """;

        var towns = IrishWikipediaParser.ParseRoutingTowns(html);
        towns.Should().HaveCount(2);
        towns[1].Should().Be(new IrishRoutingTown(
            "A92", "Drogheda", "Louth", "https://en.wikipedia.org/wiki/Drogheda"));
    }

    [Fact]
    public void RejectsUnexpectedOrExternalRoutingTableLinks()
    {
        const string html = """
            <table class="wikitable"><tr><th>Routing key</th><th>Post town</th><th>Post county</th></tr>
            <tr><td>A92</td><td><a href="https://example.com/wiki/Town">Town</a></td><td>Louth</td></tr>
            </table>
            """;

        var action = () => IrishWikipediaParser.ParseRoutingTowns(html);
        action.Should().Throw<InvalidDataException>();
    }

    [Theory]
    [InlineData("+353(0)91", "91")]
    [InlineData("01 (+3531)", "1")]
    [InlineData("0402", "402")]
    [InlineData("+353 (0) 504", "504")]
    public void NormalizesDomesticAndInternationalFormats(string value, string expected)
    {
        var result = IrishWikipediaParser.ParseTelephoneField(Infobox(value));
        result.Status.Should().Be("found");
        result.Codes.Should().Equal(expected);
    }

    [Fact]
    public void PreservesMultipleCodesWithoutChoosingOne()
    {
        var result = IrishWikipediaParser.ParseTelephoneField(Infobox("01 / 046"));
        result.Status.Should().Be("found");
        result.Codes.Should().Equal("1", "46");
    }

    [Theory]
    [InlineData("+44 28")]
    [InlineData("087")]
    [InlineData("01 / 087")]
    [InlineData("01 1234567")]
    public void DoesNotGuessUnsupportedOrPartialValues(string value)
    {
        var result = IrishWikipediaParser.ParseTelephoneField(Infobox(value));
        result.Status.Should().Be("unsupported");
        result.Raw.Should().Be(value);
        result.Codes.Should().BeEmpty();
    }

    [Fact]
    public void ReportsMissingFieldsInsteadOfLookingInArticleText()
    {
        var result = IrishWikipediaParser.ParseTelephoneField(
            "<p>Telephone area code 01</p><table class='infobox'><tr><th>Country</th><td>Ireland</td></tr></table>");
        result.Status.Should().Be("missing");
        result.Codes.Should().BeEmpty();
    }

    [Fact]
    public void AssignsOnlyOneUncontestedCodeAndPreservesExistingAssignments()
    {
        IrishWikipediaAreaMatcher.Decide(["91", "91"], []).Should()
            .Be(new IrishWikipediaAreaDecision("91", "assign"));
        IrishWikipediaAreaMatcher.Decide(["91", "90"], []).Status.Should().Be("ambiguous");
        IrishWikipediaAreaMatcher.Decide(["91"], ["90"]).Status.Should().Be("existing-conflict");
        IrishWikipediaAreaMatcher.Decide(["91"], ["91"]).Status.Should().Be("already-assigned");
        IrishWikipediaAreaMatcher.Decide([], []).Status.Should().Be("missing");
    }

    [Fact]
    public void UsesAnExplicitPrimaryTownAreaCodeWhenOtherTownEvidenceConflicts()
    {
        IrishWikipediaAreaMatcher.Decide(["71", "74"], [], ["74"])
            .Should().Be(new IrishWikipediaAreaDecision("74", "assign"));
        IrishWikipediaAreaMatcher.Decide(["71", "74"], ["71"], ["74"])
            .Status.Should().Be("existing-conflict");
        IrishWikipediaAreaMatcher.Decide(["71", "74"], [], ["71", "74"])
            .Status.Should().Be("ambiguous");
    }

    private static string Infobox(string value) =>
        $"<table class='infobox'><tr><th>Telephone area code</th><td>{value}<sup>[1]</sup></td></tr></table>";

    [Fact]
    public void ReadsMunicipalTownLinksAndCensusAliasesWithoutPopulation()
    {
        const string html = """
            <table class="wikitable"><tr><th>Column name</th><th>Meaning</th></tr>
            <tr><th>Council</th><td>Explanation</td></tr><tr><th>Core County</th><td>Explanation</td></tr></table>
            <table class="wikitable"><tr><th>Name(s)</th><th>Council</th><th>Core County</th><th>2011 Total</th></tr>
            <tr><td><a href="/wiki/Bagenalstown">Bagenalstown</a> (<i>Muine Bheag</i>)<sup>[1]</sup></td>
            <td>Town</td><td>Carlow</td><td>2,532</td></tr></table>
            """;
        var towns = IrishWikipediaParser.ParseMunicipalities(html);
        towns.Should().ContainSingle();
        towns[0].Name.Should().Be("Bagenalstown");
        towns[0].Aliases.Should().Contain("Muine Bheag");
        towns[0].ArticleUrl.Should().Be("https://en.wikipedia.org/wiki/Bagenalstown");
    }

    [Fact]
    public void RejectsUnsafeMunicipalArticleLinks()
    {
        const string html = """
            <table class="wikitable"><tr><th>Council</th><th>Core County</th></tr>
            <tr><td><a href="/wiki/Category:Towns">Town</a></td><td>Town</td><td>Louth</td></tr></table>
            """;
        var parse = () => IrishWikipediaParser.ParseMunicipalities(html);
        parse.Should().Throw<InvalidDataException>();
    }

    [Theory]
    [InlineData("A92, A92 / A91 Z99", "A91,A92")]
    [InlineData("D01 to D03, D6W", "D01,D02,D03,D6W")]
    [InlineData("D01\u201303", "D01,D02,D03")]
    public void ReadsKnownRoutingKeysFromLinkedInfoboxLabel(string raw, string expected)
    {
        var result = IrishWikipediaParser.ParseEircodeField(
            $"<table class='infobox'><tr><th><a href='/wiki/Eircode'>Eircode</a> routing key</th><td>{raw}<sup>[1]</sup></td></tr></table>",
            new HashSet<string> { "A91", "A92", "D01", "D02", "D03", "D6W" });
        result.Status.Should().Be("found");
        result.RoutingKeys.Should().Equal(expected.Split(','));
        result.Raw.Should().Be(raw);
    }

    [Theory]
    [InlineData("A92 C3D4")]
    [InlineData("A92C3D4")]
    [InlineData("A91, A92 C3D4")]
    public void DoesNotTurnAddressEircodesIntoTownCoverage(string raw)
    {
        var result = IrishWikipediaParser.ParseEircodeField(
            $"<table class='infobox'><tr><th>Eircode</th><td>{raw}</td></tr></table>",
            new HashSet<string> { "A91", "A92" });
        result.Status.Should().Be("address-only-or-mixed");
        result.RoutingKeys.Should().BeEmpty();
    }

    [Fact]
    public void DoesNotExtractEircodeReferencesFromArticleBody()
    {
        IrishWikipediaParser.ParseEircodeField("<p>Eircode A92</p>", new HashSet<string> { "A92" })
            .Status.Should().Be("missing");
    }

    [Fact]
    public void KeepsOnlyRecognizedCensusTownSuffixesAsNameAliases()
    {
        IrishWikipediaParser.NormalizeCsoTownName("Dublin city and suburbs").Should().Be("DUBLIN");
        IrishWikipediaParser.NormalizeCsoTownName("Bray town and environs").Should().Be("BRAY");
        IrishWikipediaParser.NormalizeCsoTownName("Dublin County").Should().Be("DUBLINCOUNTY");
    }

    [Fact]
    public void PreservesNativeLeadingTownAndRanksDistinctFollowUpsDeterministically()
    {
        var references = new[]
        {
            new IrishCityReference("CSO", "large", "Drogheda", 44135, true, "infobox"),
            new IrishCityReference("CSO", "native", "Ardee", 5554, false, "routing list"),
            new IrishCityReference("CSO", "other", "Other", 1000, false, "routing list"),
            new IrishCityReference("CSO", "large", "Drogheda", 44135, false, "routing list")
        };
        var ranked = IrishCityRanker.Rank("Ardee", references);
        ranked.Select(candidate => candidate.Place.Name).Should().Equal("Ardee", "Drogheda", "Other");
        ranked.Select(candidate => candidate.Rank).Should().Equal(1, 2, 3);
        ranked.Should().Equal(IrishCityRanker.Rank("Ardee", references.Reverse()));
    }

    [Fact]
    public void ExplicitPrimaryTownOverrideOutranksTheSourcePlaceName()
    {
        var references = new[]
        {
            new IrishCityReference("wiki", "bundoran", "Bundoran", 2599, true, "source city"),
            new IrishCityReference("wiki", "donegal", "Donegal", 2749, false, "county seat",
                IsPrimaryTown: true, PrimaryCountyIso: "IE-DL")
        };

        var ranked = IrishCityRanker.Rank("Bundoran", references);

        ranked[0].Place.Name.Should().Be("Donegal");
        ranked[0].Confidence.Should().Be("medium");
        ranked[0].Place.PrimaryCountyIso.Should().Be("IE-DL");
    }

    [Fact]
    public void CapsRankedCandidatesAndBreaksPopulationTiesByTownName()
    {
        var references = Enumerable.Range(0, 12).Select(index =>
            new IrishCityReference("wiki", index.ToString(), $"Town {index:D2}", 100, false, "list")).ToArray();
        var ranked = IrishCityRanker.Rank(null, references.Reverse());
        ranked.Should().HaveCount(10);
        ranked[0].Place.Name.Should().Be("Town 00");
        ranked[^1].Rank.Should().Be(10);
    }

    [Theory]
    [InlineData("Total", "2,773", 2773)]
    [InlineData("Urban", "523", 523)]
    public void ReadsDatedWikipediaTownPopulation(string label, string value, long expected)
    {
        var html = $"<table class='infobox'><tr><th>County</th><td>County Dublin</td></tr>"
            + $"<tr><th colspan='2'>Population (2022)<sup>[1]</sup></th></tr><tr><th>{label}</th><td>{value}</td></tr></table>";
        var metadata = IrishWikipediaParser.ParseTownMetadata(html, new Dictionary<string, string> { ["Dublin"] = "IE-D" });
        metadata.Population.Should().Be(expected);
        metadata.PopulationYear.Should().Be(2022);
        metadata.CountyCodes.Should().Equal("IE-D");
        metadata.PopulationStatus.Should().Be("found");
    }

    [Theory]
    [InlineData("Population (2011)", "Population Change", "31.1%")]
    [InlineData("Population", "Total", "1234")]
    [InlineData("Population (2022)", "Total", "1234.5")]
    [InlineData("Population (2022)", "Total", "approx. 1234")]
    public void DoesNotInventPopulationFromChangesUndatedOrPartialNumbers(string heading, string label, string value)
    {
        var html = $"<table class='infobox'><tr><th>{heading}</th></tr><tr><th>{label}</th><td>{value}</td></tr></table>";
        var metadata = IrishWikipediaParser.ParseTownMetadata(html, new Dictionary<string, string>());
        metadata.Population.Should().BeNull();
    }

    [Fact]
    public void ReadsCountyIsoDirectoryWithoutConfusingProvinceCodes()
    {
        const string html = """
            <table class="wikitable"><tr><th>Code</th><th>Name</th></tr>
            <tr><td>IE-C</td><td>Connacht</td></tr></table>
            <table class="wikitable"><tr><th>Code</th><th>Name</th><th>Irish</th><th>In province</th></tr>
            <tr><td>IE-CO</td><td>Cork</td><td>Corcaigh</td><td>M</td></tr></table>
            """;
        var counties = IrishWikipediaParser.ParseCountyIsoCodes(html);
        counties.Should().ContainSingle().Which.Should().Be(new KeyValuePair<string, string>("Cork", "IE-CO"));
        IrishWikipediaParser.FindCountyCodes("County Cork", counties).Should().Equal("IE-CO");
        IrishWikipediaParser.FindCountyCodes("Corktown", counties).Should().BeEmpty();
    }

    [Fact]
    public void CountyVotesUseStrictThresholdAndDoNotCountDuplicateTownReferences()
    {
        var references = Enumerable.Range(0, 10).Select(index =>
            new IrishTownCounty($"town-{index}", index == 9 ? ["IE-KE"] : ["IE-D"])).ToArray();
        IrishCountyMatcher.Decide(references).CountyIso.Should().BeNull();
        var above = references.Append(new IrishTownCounty("town-10", ["IE-D"])).ToArray();
        var decision = IrishCountyMatcher.Decide(above.Concat([above[0]]));
        decision.CountyIso.Should().Be("IE-D");
        decision.TotalTowns.Should().Be(11);
        decision.CountyTowns.Should().Be(10);
    }

    [Fact]
    public void UsesPrimaryPlaceCountyWhenWholeRoutingAreaEvidenceIsAmbiguous()
    {
        var decision = IrishCountyMatcher.Decide(
        [
            new("Leixlip", ["IE-D", "IE-KE"]),
            new("Maynooth", ["IE-KE"])
        ], "IE-KE");

        decision.CountyIso.Should().Be("IE-KE");
        decision.Status.Should().Be("primary-place-county");
        decision.CountyTowns.Should().Be(2);
    }

    [Fact]
    public void MultiCountyAndUnknownTownsRemainInTheCountyDenominator()
    {
        var references = new[]
        {
            new IrishTownCounty("one", ["IE-LH"]),
            new IrishTownCounty("two", ["IE-LH","IE-MH"]),
            new IrishTownCounty("three", [])
        };
        var decision = IrishCountyMatcher.Decide(references);
        decision.CountyIso.Should().BeNull();
        decision.TotalTowns.Should().Be(3);
        decision.CountyTowns.Should().Be(1);
    }

    [Fact]
    public void DatedParishTableResolvesAnInconsistentInfoboxWithoutClaimingTownGeography()
    {
        const string html = """
            <table class="infobox"><tr><td class="infobox-subheader">Parish</td></tr>
            <tr><th>Population (2011)</th></tr><tr><th>Rural</th><td>2,725</td></tr></table>
            <table class="wikitable"><tr><th></th><th>Population</th><th>Change</th></tr>
            <tr><td>2011</td><td>2633</td><td>10%</td></tr><tr><td>2016</td><td>2725</td><td>3.5%</td></tr></table>
            """;
        var metadata = IrishWikipediaParser.ParseTownMetadata(html, new Dictionary<string, string>());
        metadata.Population.Should().Be(2725);
        metadata.PopulationYear.Should().Be(2016);
        metadata.PopulationGeography.Should().Be("wikipedia-parish-electoral-divisions");
        metadata.PopulationStatus.Should().Be("found-table-infobox-conflict");
    }

    [Theory]
    [InlineData("+353949630008", "94")]
    [InlineData("+353217336002", "21")]
    public void UsesOnlyTheLocalDirectoryContactNotRegionalOfficeNumbers(string telephone, string expected)
    {
        var html = $"<h1>Ballyhaunis</h1><p>F35 N440</p><a href='tel:{telephone}'>Call</a>"
            + "<p>Divisional office</p><a href='tel:+3539620560'>Other</a>";
        var field = IrishWikipediaParser.ParseTownContact(html, "Ballyhaunis", "F35");
        field.Codes.Should().Equal(expected);
    }

    [Fact]
    public void ReadsSchoolContactPrefixesButRejectsWrongPostalAddresses()
    {
        const string html = "<h1>Oldtown</h1><p>A45 YD60</p><p>Telephone: 018432060</p>";
        IrishWikipediaParser.ParseTownContact(html, "Oldtown", "A45").Codes.Should().Equal("1");
        IrishWikipediaParser.ParseTownContact(html, "Oldtown", "P14").Status.Should().Be("locality-mismatch");
    }

    [Fact]
    public void CrossBorderCountyEvidenceCannotBecomeASingleRepublicCountyVote()
    {
        var codes = IrishWikipediaParser.FindCountyCodes("Donegal and Tyrone",
            new Dictionary<string, string> { ["Donegal"] = "IE-DL" });
        codes.Should().Equal("IE-DL", "non-IE-county");
        IrishCountyMatcher.Decide([new("town", codes)]).CountyIso.Should().BeNull();
    }

    [Theory]
    [InlineData("+447911123456")]
    [InlineData("+353871234567")]
    public void RejectsForeignAndMobileContacts(string telephone)
    {
        var field = IrishWikipediaParser.ParseTownContact($"<h1>Oldtown</h1><a href='tel:{telephone}'>Call</a>", "Oldtown", null);
        field.Status.Should().Be("unsupported");
        field.Codes.Should().BeEmpty();
    }
}
