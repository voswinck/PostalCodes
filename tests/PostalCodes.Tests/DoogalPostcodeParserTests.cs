using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class DoogalPostcodeParserTests
{
    [Fact]
    public void ReadsSingleRoadAndMostRecentOutputAreaWithoutConfusingQuotedCommas()
    {
        const string csv = """
            Postcode,Roads,Population,Census output area,Census output area 2021
            WF3 1SG,Station Lane,2,E00058174,E00058175
            AB1 0AA,"First Road, Second Road",,S00090303,
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var records = DoogalPostcodeParser.ReadCsv(stream).ToArray();

        records.Should().BeEquivalentTo(new[]
        {
            new DoogalPostcodeRecord("WF31SG", "Station Lane", "E00058175", 2021, 2),
            new DoogalPostcodeRecord("AB10AA", null, "S00090303", 2011, null)
        }, options => options.WithStrictOrdering());
    }

    [Fact]
    public void RejectsMalformedPopulation()
    {
        const string csv = """
            Postcode,Roads,Population,Census output area,Census output area 2021
            WF3 1SG,Station Lane,bad,,
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var action = () => DoogalPostcodeParser.ReadCsv(stream).ToArray();
        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void ExtractsPostTownOnlyFromMatchingPostcode()
    {
        const string html = """
            <meta itemprop="postalCode" content="WF3 1SG">
            <table><tr><th>Post Town</th><td>Wakefield</td></tr></table>
            """;
        DoogalPostcodeParser.ParsePostTown(html, "WF31SG").Should().Be("Wakefield");
        var action = () => DoogalPostcodeParser.ParsePostTown(html, "WF31SH");
        action.Should().Throw<InvalidDataException>();
    }

    [Theory]
    [InlineData("North Ward")]
    [InlineData("First/Second")]
    [InlineData("First, Second")]
    public void DoesNotUseInvalidPostTown(string city)
    {
        var html = $"""
            <meta itemprop="postalCode" content="WF3 1SG">
            <table><tr><th>Post Town</th><td>{city}</td></tr></table>
            """;
        DoogalPostcodeParser.ParsePostTown(html, "WF3 1SG").Should().BeNull();
    }
}
