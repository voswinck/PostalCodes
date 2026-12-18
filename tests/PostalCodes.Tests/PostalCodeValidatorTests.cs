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

    [Theory]
    [InlineData("FR", "01001", true)]
    [InlineData("FR", "01001AIR", false)]
    [InlineData("GP", "97100", true)]
    [InlineData("RE", "97401CEDEX", false)]
    public void IsValid_EnforcesFrenchPostalCodeShape(
        string countryIso, string postalCode, bool expected)
    {
        var record = ValidRecord() with
        {
            CountryIso = countryIso,
            PostalCode = postalCode,
            PostalCodeNormalized = postalCode
        };

        PostalCodeValidator.IsValid(record).Should().Be(expected);
    }

    [Theory]
    [InlineData("K1A0B1", true)]
    [InlineData("K1A 0B1", true)]
    [InlineData("W1A0B1", false)]
    [InlineData("KAA0B1", false)]
    [InlineData("K1A0B", false)]
    public void IsValid_EnforcesCanadianPostalCodeShape(
        string postalCode, bool expected)
    {
        var record = ValidRecord() with
        {
            CountryIso = "CA",
            PostalCode = postalCode,
            PostalCodeNormalized = PostalCodeValidator.NormalizePostalCode(postalCode)
        };

        PostalCodeValidator.IsValid(record).Should().Be(expected);
    }

    [Theory]
    [InlineData("1050", true)]
    [InlineData("5B", false)]
    [InlineData("10500", false)]
    public void IsValid_EnforcesDanishPostalCodeShape(
        string postalCode, bool expected)
    {
        var record = ValidRecord() with
        {
            CountryIso = "DK",
            PostalCode = postalCode,
            PostalCodeNormalized = postalCode
        };

        PostalCodeValidator.IsValid(record).Should().Be(expected);
    }

    [Theory]
    [InlineData("1000-001", true)]
    [InlineData("1234567", true)]
    [InlineData("010204", false)]
    [InlineData("1250", false)]
    [InlineData("1049-046LISBOA", false)]
    public void IsValid_EnforcesPortuguesePostalCodeShape(
        string postalCode, bool expected)
    {
        var record = ValidRecord() with
        {
            CountryIso = "PT",
            PostalCode = postalCode,
            PostalCodeNormalized = PostalCodeValidator.NormalizePostalCode(postalCode)
        };

        PostalCodeValidator.IsValid(record).Should().Be(expected);
    }

    [Theory]
    [InlineData("SG", "569933", true)]
    [InlineData("SG", "9", false)]
    [InlineData("RO", "010001", true)]
    [InlineData("RO", "12345", false)]
    [InlineData("KR", "06123", true)]
    [InlineData("KR", "120010", false)]
    [InlineData("MX", "01000", true)]
    [InlineData("MX", "0100", false)]
    [InlineData("IN", "110001", true)]
    [InlineData("IN", "PINCODE110001", false)]
    [InlineData("JP", "100-0001", true)]
    [InlineData("JP", "100000", false)]
    [InlineData("RU", "101000", true)]
    [InlineData("RU", "10100", false)]
    [InlineData("PL", "00-001", true)]
    [InlineData("PL", "02135WARSZAWA", false)]
    [InlineData("UA", "01001", true)]
    [InlineData("UA", "0100", false)]
    [InlineData("SE", "113 51", true)]
    [InlineData("SE", "619XX", false)]
    [InlineData("BR", "13010-111", true)]
    [InlineData("BR", "13010", false)]
    [InlineData("ID", "10110", true)]
    [InlineData("ID", "98765", true)]
    [InlineData("ID", "00000", false)]
    [InlineData("ID", "08771", false)]
    [InlineData("ID", "101100", false)]
    [InlineData("NG", "200255", true)]
    [InlineData("NG", "FC 02 A09 DB 09", true)]
    [InlineData("NG", "000234", false)]
    [InlineData("NG", "01021110018", false)]
    [InlineData("NG", "FC02A09DB0", false)]
    [InlineData("NG", "15FC02A09DB", false)]
    [InlineData("NG", "ÉC02A09DB09", false)]
    [InlineData("MM", "05011", true)]
    [InlineData("MM", "501001", true)]
    [InlineData("MM", "MMR004", false)]
    [InlineData("MM", "1129111293", false)]
    [InlineData("MM", "50100١", false)]
    [InlineData("EE", "10111", true)]
    [InlineData("EE", "1004", false)]
    [InlineData("LU", "1234", true)]
    [InlineData("LU", "L-1234", true)]
    [InlineData("LU", "L12345", false)]
    [InlineData("LU", "12345678", false)]
    [InlineData("NL", "1011", true)]
    [InlineData("NL", "1087VJ", true)]
    [InlineData("NL", "CH624ZD", false)]
    [InlineData("IT", "00100", true)]
    [InlineData("IT", "0010", false)]
    [InlineData("BG", "1000", true)]
    [InlineData("BG", "563", false)]
    [InlineData("AL", "1001", true)]
    [InlineData("AL", "10011028", false)]
    [InlineData("AL", "1001TIRANA", false)]
    [InlineData("AL", "100١", false)]
    [InlineData("AM", "0063", true)]
    [InlineData("AM", "00010099", false)]
    [InlineData("AM", "375010", false)]
    [InlineData("AD", "AD400", true)]
    [InlineData("AD", "AD-400", true)]
    [InlineData("AD", "200AD", false)]
    [InlineData("AD", "AD40", false)]
    [InlineData("AD", "AD40١", false)]
    [InlineData("SK", "01001", true)]
    [InlineData("SK", "01302POSTA", false)]
    [InlineData("CO", "110111", true)]
    [InlineData("CO", "11", false)]
    [InlineData("EC", "170515", true)]
    [InlineData("EC", "17051", false)]
    [InlineData("EC", "1705150", false)]
    [InlineData("EC", "EC050150", false)]
    [InlineData("EC", "17051١", false)]
    [InlineData("BY", "220030", true)]
    [InlineData("BY", "1593", false)]
    [InlineData("FI", "00100", true)]
    [InlineData("FI", "0010000990", false)]
    [InlineData("DZ", "16000", true)]
    [InlineData("DZ", "1600", false)]
    [InlineData("MA", "10000", true)]
    [InlineData("MA", "03759", true)]
    [InlineData("MA", "4000", false)]
    [InlineData("MA", "1000010220", false)]
    [InlineData("MA", "1000١", false)]
    [InlineData("ZA", "2000", true)]
    [InlineData("ZA", "B1900B1916", false)]
    [InlineData("CH", "8001", true)]
    [InlineData("CH", "89257", false)]
    [InlineData("CN", "100000", true)]
    [InlineData("CN", "11004X", false)]
    [InlineData("TR", "06000", true)]
    [InlineData("TR", "01", false)]
    [InlineData("AU", "2000", true)]
    [InlineData("AU", "872", false)]
    [InlineData("HU", "1051", true)]
    [InlineData("HU", "10111239", false)]
    [InlineData("PY", "001001", true)]
    [InlineData("PY", "1110", false)]
    [InlineData("KZ", "010000", true)]
    [InlineData("KZ", "F45A", false)]
    [InlineData("MY", "50000", true)]
    [InlineData("MY", "5000", false)]
    [InlineData("ES", "28001", true)]
    [InlineData("ES", "280010", false)]
    [InlineData("DE", "10115", true)]
    [InlineData("DE", "1011", false)]
    [InlineData("NO", "0150", true)]
    [InlineData("NO", "150", false)]
    [InlineData("ET", "1164", true)]
    [InlineData("ET", "138", false)]
    [InlineData("ET", "37DEBREMARKOS", false)]
    [InlineData("CV", "4111", true)]
    [InlineData("CV", "11001199", false)]
    [InlineData("BT", "11001", true)]
    [InlineData("BT", "0194", false)]
    [InlineData("MG", "101", true)]
    [InlineData("MG", "00101", false)]
    [InlineData("MD", "MD-2012", true)]
    [InlineData("MD", "2012", true)]
    [InlineData("MD", "277012", false)]
    [InlineData("MD", "MD20XX", false)]
    public void IsValid_EnforcesCurrentNumericPostalCodeShapes(
        string countryIso, string postalCode, bool expected)
    {
        var record = ValidRecord() with
        {
            CountryIso = countryIso,
            PostalCode = postalCode,
            PostalCodeNormalized = PostalCodeValidator.NormalizePostalCode(postalCode)
        };

        PostalCodeValidator.IsValid(record).Should().Be(expected);
    }

    [Theory]
    [InlineData("55401", true)]
    [InlineData("55401-1234", true)]
    [InlineData("5540", false)]
    [InlineData("ABCDE", false)]
    public void IsValid_EnforcesUsZipAndZipPlusFourShapes(
        string postalCode, bool expected)
    {
        var record = ValidRecord() with
        {
            CountryIso = "US",
            PostalCode = postalCode,
            PostalCodeNormalized = PostalCodeValidator.NormalizePostalCode(postalCode)
        };

        PostalCodeValidator.IsValid(record).Should().Be(expected);
    }

    [Theory]
    [InlineData("1414", true)]
    [InlineData("C1414", true)]
    [InlineData("C1000ABF", true)]
    [InlineData("C1414QH", false)]
    [InlineData("1425EID", false)]
    public void IsValid_EnforcesArgentinePostalCodeFormats(
        string postalCode, bool expected)
    {
        var record = ValidRecord() with
        {
            CountryIso = "AR",
            PostalCode = postalCode,
            PostalCodeNormalized = PostalCodeValidator.NormalizePostalCode(postalCode)
        };

        PostalCodeValidator.IsValid(record).Should().Be(expected);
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
