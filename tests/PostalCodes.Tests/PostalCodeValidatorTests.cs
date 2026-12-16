using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class PostalCodeValidatorTests
{
    [Theory]
    [InlineData(" SW1A 1AA ", "SW1A1AA")]
    [InlineData("1011-ab", "1011AB")]
    [InlineData(" 554 01 ", "55401")]
    public void NormalizePostalCode_RemovesFormatting(string value, string expected)
    {
        PostalCodeValidator.NormalizePostalCode(value).Should().Be(expected);
    }

    [Fact]
    public void IsValid_RejectsInvalidCoordinates()
    {
        var record = ValidRecord() with { Latitude = 91m };

        PostalCodeValidator.IsValid(record).Should().BeFalse();
    }

    [Fact]
    public void IsValid_AcceptsOptionalMissingEnrichment()
    {
        PostalCodeValidator.IsValid(ValidRecord()).Should().BeTrue();
    }

    private static PostalCodeRecord ValidRecord() => new()
    {
        CountryIso = "US",
        PostalCode = "55401",
        PostalCodeNormalized = "55401",
        SourceRecordKey = "key",
        SourceUrl = "https://example.test/source",
        RetrievedAtUtc = DateTimeOffset.UtcNow
    };
}
