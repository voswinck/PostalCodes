using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class GeographicMatcherTests
{
    [Fact]
    public void RankPlaces_UsesPopulationToResolveEquallyStrongNames()
    {
        var postal = Postal("55401", "Minneapolis", state: "MN", latitude: 44.98m, longitude: -93.27m);
        var candidates = new[]
        {
            Input(postal, Place("US:CITY:SMALL", "Minneapolis", 70_000, "MN")),
            Input(postal, Place("US:CITY:LARGE", "Minneapolis", 430_000, "MN"))
        };

        var ranked = GeographicMatcher.RankPlaces(postal, candidates);

        ranked.Select(x => x.Rank).Should().Equal(1, 2);
        ranked[0].Place.StatKey.Should().Be("US:CITY:LARGE");
        ranked[0].Confidence.Should().Be("medium");
        ranked[0].Method.Should().Be("normalized-name");
    }

    [Fact]
    public void RankPlaces_PrioritizesExactStatisticalKeyOverPopulation()
    {
        var postal = Postal("10115", "Berlin", statKey: "DE:BE:11000000");
        var candidates = new[]
        {
            Input(
                postal,
                Place("DE:BY:09162000", "Munich", 1_600_000, "BY"),
                administrativeKeyMatched: false),
            Input(
                postal,
                Place("DE:BE:11000000", "Berlin", 3_600_000, "BE"),
                administrativeKeyMatched: true)
        };

        var ranked = GeographicMatcher.RankPlaces(postal, candidates);

        ranked.Should().ContainSingle(x => x.Place.StatKey == "DE:BE:11000000");
        ranked[0].Score.Should().BeGreaterThan(ranked[1].Score);
    }

    [Fact]
    public void RankPlaces_ExcludesContradictoryAdministrativeState()
    {
        var postal = Postal("80331", "Munich", state: "BY");
        var candidates = new[]
        {
            Input(postal, Place("DE:BE:11000000", "Munich", 3_600_000, "BE")),
            Input(postal, Place("DE:BY:09162000", "Munich", 1_600_000, "BY"))
        };

        var ranked = GeographicMatcher.RankPlaces(postal, candidates);

        ranked.Should().ContainSingle();
        ranked[0].Place.StateIso.Should().Be("BY");
    }

    [Fact]
    public void RankPlaces_RetainsOfficialPostalAssociationAcrossAdministrativeState()
    {
        var postal = Postal("01590", "Chancia", state: "BB");
        var official = Input(
            postal,
            Place("DE:BE:DORTAN", "Dortan", 2_000, "BE"),
            postalCodeReferenceMatched: true);

        var ranked = GeographicMatcher.RankPlaces(postal, [official]);

        ranked.Should().ContainSingle();
        ranked[0].Method.Should().Be("postal-cross-reference");
        ranked[0].Confidence.Should().Be("medium");
    }

    [Fact]
    public void RankPlaces_RejectsExactNameHundredsOfKilometersAway()
    {
        var postal = Postal(
            "03437", "Neusitz", latitude: 51.228m, longitude: 12.759m);
        var far = Place("DE:BY:NEUSITZ", "Neusitz", 2_000, "BY") with
        {
            Latitude = 49.37m,
            Longitude = 10.22m
        };

        GeographicMatcher.RankPlaces(postal, [Input(postal, far)])
            .Should().BeEmpty();
    }

    [Fact]
    public void RankAreaCodes_PrefersPolygonOverlapToWeakNameOnlyMatch()
    {
        var postal = Postal("10115", "Berlin", state: "BE");
        var candidates = new[]
        {
            new AreaCodeMatchInput("DE", "30", "Neuenhagen", "BE", OverlapPercent: 100m),
            new AreaCodeMatchInput("DE", "3342", "Berlin", "BB")
        };

        var ranked = GeographicMatcher.RankAreaCodes(postal, candidates);

        ranked[0].AreaCode.Should().Be("30");
        ranked[0].Method.Should().Be("polygon-overlap");
        ranked[0].Confidence.Should().Be("high");
    }

    [Fact]
    public void RankAreaCodes_RetainsCandidateOverlayCodesSeparately()
    {
        var postal = Postal("10001", "New York", state: "NY");
        var candidates = new[]
        {
            new AreaCodeMatchInput("US", "212", "New York", "NY", IsOverlay: true, OverlayComplex: "212/332/646/917"),
            new AreaCodeMatchInput("US", "646", "New York", "NY", IsOverlay: true, OverlayComplex: "212/332/646/917")
        };

        var ranked = GeographicMatcher.RankAreaCodes(postal, candidates);

        ranked.Should().HaveCount(2);
        ranked.Should().OnlyContain(x => x.Method.EndsWith("-overlay"));
    }

    private static PlaceMatchInput Input(
        PostalCodeRecord postal,
        StatisticalPlaceRecord place,
        bool administrativeKeyMatched = false,
        bool postalCodeReferenceMatched = false)
    {
        return new PlaceMatchInput(
            postal,
            place,
            administrativeKeyMatched,
            postalCodeReferenceMatched);
    }

    private static PostalCodeRecord Postal(
        string postalCode,
        string city,
        string? state = null,
        string? statKey = null,
        decimal? latitude = null,
        decimal? longitude = null)
    {
        var country = state == "MN" || state == "NY" ? "US" : "DE";
        return new PostalCodeRecord
        {
            CountryIso = country,
            StateIso = state,
            PostalCode = postalCode,
            PostalCodeNormalized = postalCode,
            City = city,
            StatKey = statKey,
            Latitude = latitude,
            Longitude = longitude,
            SourceRecordKey = postalCode,
            SourceUrl = "https://example.test",
            RetrievedAtUtc = DateTimeOffset.UtcNow
        };
    }

    private static StatisticalPlaceRecord Place(
        string statKey,
        string name,
        long population,
        string stateIso)
    {
        return new StatisticalPlaceRecord
        {
            CountryIso = stateIso == "MN" || stateIso == "NY" ? "US" : "DE",
            StatisticalSystem = "TEST",
            StatKey = statKey,
            Name = name,
            StateIso = stateIso,
            Population = population,
            PopulationYear = 2025,
            SourceId = "test-statistics"
        };
    }
}
