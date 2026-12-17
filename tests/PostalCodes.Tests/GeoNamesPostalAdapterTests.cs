using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class GeoNamesPostalAdapterTests
{
    [Fact]
    public void CountryCallingCode_DropsTerritoryAreaCodes()
    {
        GeoNamesPostalAdapter.NormalizeCountryCallingCode("1-787 and 1-939")
            .Should().Be("+1");
        GeoNamesPostalAdapter.NormalizeCountryCallingCode("44-1534")
            .Should().Be("+44");
    }

    [Theory]
    [InlineData("AB10 1AB", "SCT", "S12000033", "GB", "GB-SCT", "S12000033")]
    [InlineData("BT1 1AA", "NIR", "N09000003", "GB", "GB-NIR", "N09000003")]
    [InlineData("GY1 1AA", "L93000001", "", "GG", null, null)]
    [InlineData("JE1 1AA", "L93000001", "", "JE", null, null)]
    [InlineData("IM1 1AA", "M83000003", "", "IM", null, null)]
    public void LocalGbParser_PreservesLocalityAndNormalizesAdministrativeIdentity(
        string postcode, string admin1, string gss, string country, string? state, string? statKey)
    {
        var line = $"GB\t{postcode}\tLocal town\tRegion\t{admin1}\tCounty\t\tDistrict\t{gss}\t54.1\t-2.1\t6";
        LocalGbGeoNamesAdapter.TryParse(line, new Uri("file:///C:/licensed/input.txt"),
            DateTimeOffset.UtcNow, out var record).Should().BeTrue();
        record.CountryIso.Should().Be(country);
        record.StateIso.Should().Be(state);
        record.StatKey.Should().Be(statKey);
        record.City.Should().Be("Local town");
        record.Admin1Code.Should().Be(admin1);
        record.Admin3Code.Should().Be(gss.Length == 0 ? null : gss);
        record.CountryCallingCode.Should().Be("+44");
        GeoNamesPostalAdapter.TryParse(line, new Uri(record.SourceUrl), record.RetrievedAtUtc,
            out var original).Should().BeTrue();
        record.SourceRecordKey.Should().Be(original.SourceRecordKey);
    }

    [Theory]
    [InlineData("GB\tAB10 1AB\t\tScotland\tSCT\t\t\tAberdeen\tS12000033\t57.1\t-2.1\t6")]
    [InlineData("GB\tAB10 1AB\tAberdeen\tUnknown\tUNKNOWN\t\t\tAberdeen\tS12000033\t57.1\t-2.1\t6")]
    [InlineData("GB\tAB10 1AB\tAberdeen\tScotland\tSCT\t\t\tAberdeen\tS12000033\t999\t-2.1\t6")]
    public void LocalGbParser_RejectsMissingLocalityOrInvalidGeography(string line)
    {
        LocalGbGeoNamesAdapter.TryParse(line, new Uri("file:///C:/licensed/input.txt"),
            DateTimeOffset.UtcNow, out _).Should().BeFalse();
    }

    [Fact]
    public void TryParse_MapsGeoNamesColumns()
    {
        const string line =
            "DE\t10115\tBerlin\tBerlin\tBE\tBerlin\t11000\tMitte\t\t52.5323\t13.3846\t6";

        var parsed = GeoNamesPostalAdapter.TryParse(
            line,
            new Uri("https://example.test/DE.zip"),
            DateTimeOffset.Parse("2026-12-11T00:00:00Z"),
            out var record);

        parsed.Should().BeTrue();
        record.CountryIso.Should().Be("DE");
        record.PostalCode.Should().Be("10115");
        record.PostalCodeNormalized.Should().Be("10115");
        record.City.Should().Be("Berlin");
        record.Admin1Code.Should().Be("BE");
        record.Admin1Name.Should().Be("Berlin");
        record.Admin2Code.Should().Be("11000");
        record.Latitude.Should().Be(52.5323m);
        record.Longitude.Should().Be(13.3846m);
        record.CoordinateAccuracy.Should().Be(6);
        record.SourceRecordKey.Should().HaveLength(64);
    }

    [Theory]
    [InlineData("FR", "01001 CEDEX", "01001", "Bourg-en-Bresse CEDEX")]
    [InlineData("FR", "01014 CEDEX 9", "01014", "Bourg-en-Bresse CEDEX 9")]
    [InlineData("FR", "01015 CEDEX 123", "01015", "Bourg-en-Bresse CEDEX 123")]
    [InlineData("RE", "97401 CEDEX", "97401", "Saint-Denis CEDEX")]
    public void TryParse_MovesFrenchCedexSuffixIntoCity(
        string countryIso, string sourcePostalCode, string postalCode, string city)
    {
        var line =
            $"{countryIso}\t{sourcePostalCode}\t{city.Split(" CEDEX")[0]}\t\t\t\t\t\t\t-21.1\t55.5";

        GeoNamesPostalAdapter.TryParse(
            line,
            new Uri("https://example.test/FR.zip"),
            DateTimeOffset.UtcNow,
            out var record).Should().BeTrue();

        record.PostalCode.Should().Be(postalCode);
        record.PostalCodeNormalized.Should().Be(postalCode);
        record.City.Should().Be(city);
        PostalCodeValidator.IsValid(record).Should().BeTrue();
    }

    [Fact]
    public void TryParse_DoesNotMoveCedexForNonFrenchCountries()
    {
        const string line =
            "DE\t01001 CEDEX 9\tBourg-en-Bresse\t\t\t\t\t\t\t48.2\t5.2";

        GeoNamesPostalAdapter.TryParse(
            line,
            new Uri("https://example.test/DE.zip"),
            DateTimeOffset.UtcNow,
            out var record).Should().BeTrue();

        record.PostalCode.Should().Be("01001 CEDEX 9");
        record.City.Should().Be("Bourg-en-Bresse");
    }

    [Theory]
    [InlineData("US\t35270\tBirmingham\tAlabama\tAL\tJefferson\t073\t\t\t33.5206\t-86.8025\t")]
    [InlineData("US\t35270\tBirmingham\tAlabama\tAL\tJefferson\t073\t\t\t33.5206\t-86.8025")]
    public void TryParse_AllowsMissingAccuracy(string line)
    {
        var parsed = GeoNamesPostalAdapter.TryParse(
            line,
            new Uri("https://example.test/US.zip"),
            DateTimeOffset.UtcNow,
            out var record);

        parsed.Should().BeTrue();
        record.CoordinateAccuracy.Should().NotHaveValue();
    }

    [Theory]
    [InlineData("US\t55401\tMinneapolis\tMinnesota\tMN\tHennepin\t053\t\t\t44.9778")]
    [InlineData("US\t55401\tMinneapolis\tMinnesota\tMN\tHennepin\t053\t\t\t44.9778\t-93.2650\tinvalid")]
    [InlineData("invalid")]
    public void TryParse_RejectsMalformedRows(string line)
    {
        GeoNamesPostalAdapter.TryParse(
                line,
                new Uri("https://example.test/file.zip"),
                DateTimeOffset.UtcNow,
                out _)
            .Should().BeFalse();
    }
}
