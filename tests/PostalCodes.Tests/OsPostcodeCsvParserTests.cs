using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class OsPostcodeCsvParserTests
{
    [Theory]
    [InlineData("sw1a1aa", "GB", "SW1A 1AA", 51.5, -0.1)]
    [InlineData("BT1 1AA", "NI", "BT1 1AA", 54.6, -5.9)]
    public void ParsesUnitsAndQuotedFields(string code, string region, string expected, double lat, double lon)
    {
        var csv = FormattableString.Invariant(
            $"postcode,latitude,longitude,versionavailabletodate,geometry\n{code},{lat},{lon},,\"POINT (1 2)\"");
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
        var record = OsPostcodeCsvParser.Parse(stream, region, "https://api.os.uk/downloads/v1/test", DateTimeOffset.UnixEpoch).Single();
        record.PostalCode.Should().Be(expected);
        record.CountryIso.Should().Be("GB");
        record.Latitude.Should().Be((decimal)lat);
        record.StateIso.Should().Be(region == "NI" ? "GB-NIR" : null);
        record.SourceRecordKey.Should().HaveLength(64);
    }

    [Theory]
    [InlineData("BT1 1AA,54.6,-5.9,", "GB")]
    [InlineData("SW1A 1AA,51.5,-0.1,", "NI")]
    [InlineData("SW1A 1AA,999,-0.1,", "GB")]
    [InlineData("SW1A,51.5,-0.1,", "GB")]
    public void RejectsInvalidOrWrongRegionRows(string row, string region)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(
            "postcode,latitude,longitude,versionavailabletodate\n" + row));
        var action = () => OsPostcodeCsvParser.Parse(stream, region, "https://api.os.uk/", DateTimeOffset.UnixEpoch).ToArray();
        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void SkipsSupersededFeatures()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(
            "postcode,latitude,longitude,versionavailabletodate\nSW1A 1AA,51.5,-0.1,2026-01-01"));
        OsPostcodeCsvParser.Parse(stream, "GB", "https://api.os.uk/", DateTimeOffset.UnixEpoch)
            .Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-date")]
    [InlineData("2026-12-11")]
    public void BlocksMissingOrExpiredEntitlements(string? expiry)
    {
        var action = () => OsPostcodeAdapter.ValidateLicence(expiry, new DateTime(2026, 12, 12));
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AcceptsConfirmedEntitlementThroughItsExpiryDay() =>
        OsPostcodeAdapter.ValidateLicence("2026-12-12", new DateTime(2026, 12, 12, 12, 0, 0));
}
