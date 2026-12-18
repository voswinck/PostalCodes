using FluentAssertions;
using PostalCodes.SqlServer;
using System.Reflection;

namespace PostalCodes.Tests;

public sealed class SqlServerCountryDatabaseRouterTests
{
    [Theory]
    [InlineData("gb", "PostalCodes_GB")]
    [InlineData("US", "PostalCodes_US")]
    public void BuildsSafeCountryDatabaseNames(string iso, string expected)
    {
        SqlServerCountryDatabaseRouter.DatabaseNameForCountry(iso).Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("GB'; DROP DATABASE devdb;--")]
    [InlineData("ABC")]
    public void RejectsUnsafeCountryDatabaseNames(string iso)
    {
        var action = () => SqlServerCountryDatabaseRouter.DatabaseNameForCountry(iso);
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void GbViewKeepsRoyalMailAndDoogalAddressesAheadOfReviewedInstitution()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["GB"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain(
            "COALESCE(royalMail.SuburbOrAddress, observation.SuburbOrAddress, doogal.Road,");
        sql.Should().Contain(
            "WHEN royalMail.SuburbOrAddress IS NULL AND doogal.Road IS NULL AND observation.SuburbOrAddress IS NULL");
    }

    [Fact]
    public void CountryViewUsesOnlyNonExcludedObservations()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["ET"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain("FROM geo.PostalObservationExclusion AS exclusion");
        sql.Should().Contain("exclusion.SourceRecordKey = observation.SourceRecordKey");
        sql.Should().Contain("FROM validPostalObservations AS alternative");
        sql.Should().Contain("INNER JOIN validPostalObservations AS rankedObservation");
        sql.Should().Contain("excludedObservation.SourceUrl = candidate.SourceUrl");
        sql.Should().Contain("excludedObservation.PostalCodeNormalized = candidate.PostalCodeNormalized");
    }

    [Fact]
    public void ReviewedLocalityDoesNotDuplicateCityAsAddress()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["ET"]).Should().BeOfType<string>().Subject;

        sql.Split("AND observation.City <> primaryCity.City").Should().HaveCount(3);
    }

    [Fact]
    public void ReviewedAlternateNameCanBeExcludedFromAddressAndProvenance()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["BG"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain("JSON_VALUE(candidate.Evidence, '$.SuppressSourceCityAsAddress')");
        sql.Split("COALESCE(primaryCity.SuppressSourceCityAsAddress, N'false') <> N'true'")
            .Should().HaveCount(3);
    }

    [Fact]
    public void LuxembourgViewKeepsItsNullablePostalCodeContract()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["LU"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain("CAST(CASE WHEN observation.KeyCountryIso = N'LU'");
        sql.Should().Contain("END AS nvarchar(40)) AS PostalCode,");
        sql.Should().NotContain("observation.PostalCode) AS PostalCode,");
    }

    [Fact]
    public void AlbaniaAndArmeniaViewsRequireFourAsciiDigits()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["AL"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain(
            "CountryIso NOT IN (N'AL', N'AM') OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE");
    }

    [Fact]
    public void MoroccoViewRequiresFiveAsciiDigits()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["MA"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain(
            "CountryIso <> N'MA' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE");
        sql.Should().Contain("N'[0-9][0-9][0-9][0-9][0-9]'");
    }

    [Fact]
    public void AndorraViewRequiresCountryPrefixAndThreeAsciiDigits()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["AD"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain(
            "CountryIso <> N'AD' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE");
        sql.Should().Contain("N'AD[0-9][0-9][0-9]'");
    }

    [Fact]
    public void EcuadorViewRequiresSixAsciiDigits()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["EC"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain(
            "CountryIso <> N'EC' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE");
        sql.Should().Contain("N'[0-9][0-9][0-9][0-9][0-9][0-9]'");
    }

    [Fact]
    public void MyanmarViewAcceptsFiveOrSixAsciiDigits()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["MM"]).Should().BeOfType<string>().Subject;

        sql.Should().MatchRegex(
            @"CountryIso <> N'MM'\s+OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE N'\[0-9\]\[0-9\]\[0-9\]\[0-9\]\[0-9\]'\s+OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE N'\[0-9\]\[0-9\]\[0-9\]\[0-9\]\[0-9\]\[0-9\]'");
    }

    [Fact]
    public void ReviewedLocalityCanSuppressStateAndRetainItsOwnPopulation()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["ET"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain("WHEN primaryCity.SuppressState = N'true' THEN NULL");
        sql.Should().Contain("AND primaryCity.UseObservationPopulation = N'true'");
        sql.Should().Contain("THEN observation.Population");
        sql.Should().Contain("THEN observation.SourceUrl ELSE primaryCity.PopulationSourceUrl");
    }

    [Fact]
    public void CountryViewFiltersNigeriaPostalShapesWithBinaryLetterRanges()
    {
        var method = typeof(SqlServerCountryDatabaseRouter).GetMethod(
            "PostalViewSql", BindingFlags.NonPublic | BindingFlags.Static);
        method.Should().NotBeNull();
        var sql = method!.Invoke(null, ["NG"]).Should().BeOfType<string>().Subject;

        sql.Should().Contain("CountryIso <> N'NG'");
        sql.Should().Contain("PostalCodeNormalized LIKE N'[1-9][0-9][0-9][0-9][0-9][0-9]'");
        sql.Should().Contain("PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE");
    }
}
