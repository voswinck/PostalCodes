namespace PostalCodes.Core;

public static class PostalCodeValidator
{
    public static bool IsValid(PostalCodeRecord record)
    {
        return record.CountryIso.Length == 2
            && record.CountryIso.All(char.IsLetter)
            && !string.IsNullOrWhiteSpace(record.PostalCode)
            && !string.IsNullOrWhiteSpace(record.PostalCodeNormalized)
            && !string.IsNullOrWhiteSpace(record.SourceRecordKey)
            && IsValidFrenchPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidCanadianPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidDutchPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidLuxembourgPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidMoldovanPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidNigerianPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidFixedNumericPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidMyanmarPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidAndorranPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidUsPostalCode(record.CountryIso, record.PostalCodeNormalized)
            && IsValidArgentinePostalCode(record.CountryIso, record.PostalCodeNormalized)
            && (!record.Latitude.HasValue || record.Latitude is >= -90m and <= 90m)
            && (!record.Longitude.HasValue || record.Longitude is >= -180m and <= 180m);
    }

    public static string NormalizePostalCode(string postalCode)
    {
        return new string(postalCode
            .Trim()
            .Where(char.IsLetterOrDigit)
            .Select(char.ToUpperInvariant)
            .ToArray());
    }

    private static bool IsValidFrenchPostalCode(string countryIso, string normalizedPostalCode)
    {
        if (countryIso is not ("FR" or "MC" or "GP" or "MQ" or "GF" or "RE" or "PM"
            or "YT" or "BL" or "MF" or "WF" or "PF" or "NC"))
        {
            return true;
        }

        return normalizedPostalCode.Length == 5
            && normalizedPostalCode.All(char.IsAsciiDigit);
    }

    private static bool IsValidCanadianPostalCode(
        string countryIso, string normalizedPostalCode)
    {
        if (countryIso != "CA")
        {
            return true;
        }

        const string firstPositionLetters = "ABCEGHJKLMNPRSTVXY";
        const string otherLetterPositions = "ABCEGHJKLMNPRSTVWXYZ";
        return normalizedPostalCode.Length == 6
            && firstPositionLetters.Contains(normalizedPostalCode[0])
            && char.IsAsciiDigit(normalizedPostalCode[1])
            && otherLetterPositions.Contains(normalizedPostalCode[2])
            && char.IsAsciiDigit(normalizedPostalCode[3])
            && otherLetterPositions.Contains(normalizedPostalCode[4])
            && char.IsAsciiDigit(normalizedPostalCode[5]);
    }

    private static bool IsValidFixedNumericPostalCode(
        string countryIso, string normalizedPostalCode)
    {
        var expectedLength = countryIso switch
        {
            "AL" or "AM" or "DK" or "NO" or "BG" or "ZA" or "CH" or "AU" or "HU" or "ET" or "CV" => 4,
            "PT" => 7,
            "RO" or "IN" or "RU" or "CO" or "BY" or "CN" or "KZ" or "PY" or "EC" => 6,
            "SG" => 6,
            "JP" => 7,
            "KR" or "MX" or "PL" or "SE" or "ID" or "EE"
                or "UA" or "ES" or "DE" or "IT" or "SK" or "TR" or "MY"
                or "FI" or "DZ" or "BT" or "MA" => 5,
            "MG" => 3,
            "BR" => 8,
            _ => 0
        };
        return expectedLength == 0
            || (normalizedPostalCode.Length == expectedLength
                && IsAsciiDigits(normalizedPostalCode)
                && (countryIso != "ID" || normalizedPostalCode[0] != '0'));
    }

    private static bool IsValidLuxembourgPostalCode(
        string countryIso, string normalizedPostalCode) =>
        countryIso != "LU"
        || (normalizedPostalCode.Length == 4 && IsAsciiDigits(normalizedPostalCode))
        || (normalizedPostalCode.Length == 5
            && normalizedPostalCode[0] == 'L'
            && IsAsciiDigits(normalizedPostalCode[1..]));

    private static bool IsValidMoldovanPostalCode(
        string countryIso, string normalizedPostalCode) =>
        countryIso != "MD"
        || (normalizedPostalCode.Length == 4 && IsAsciiDigits(normalizedPostalCode))
        || (normalizedPostalCode.Length == 6
            && normalizedPostalCode.StartsWith("MD", StringComparison.Ordinal)
            && IsAsciiDigits(normalizedPostalCode[2..]));

    private static bool IsValidDutchPostalCode(
        string countryIso, string normalizedPostalCode) =>
        countryIso != "NL"
        || (normalizedPostalCode.Length == 4 && IsAsciiDigits(normalizedPostalCode))
        || (normalizedPostalCode.Length == 6
            && IsAsciiDigits(normalizedPostalCode[..4])
            && normalizedPostalCode[4..].All(char.IsAsciiLetter));

    private static bool IsValidNigerianPostalCode(
        string countryIso, string normalizedPostalCode) =>
        countryIso != "NG"
        || (normalizedPostalCode.Length == 6
            && normalizedPostalCode[0] is >= '1' and <= '9'
            && IsAsciiDigits(normalizedPostalCode))
        || (normalizedPostalCode.Length == 11
            && normalizedPostalCode[..2].All(char.IsAsciiLetterUpper)
            && normalizedPostalCode[2..].All(character =>
                char.IsAsciiLetterUpper(character) || char.IsAsciiDigit(character)));

    private static bool IsValidMyanmarPostalCode(
        string countryIso, string normalizedPostalCode) =>
        countryIso != "MM"
        || (normalizedPostalCode.Length is 5 or 6
            && IsAsciiDigits(normalizedPostalCode));

    private static bool IsValidAndorranPostalCode(
        string countryIso, string normalizedPostalCode) =>
        countryIso != "AD"
        || (normalizedPostalCode.Length == 5
            && normalizedPostalCode.StartsWith("AD", StringComparison.Ordinal)
            && IsAsciiDigits(normalizedPostalCode[2..]));

    private static bool IsValidUsPostalCode(
        string countryIso, string normalizedPostalCode) =>
        countryIso != "US"
        || (normalizedPostalCode.Length is 5 or 9
            && IsAsciiDigits(normalizedPostalCode));

    private static bool IsValidArgentinePostalCode(
        string countryIso, string normalizedPostalCode)
    {
        if (countryIso != "AR")
        {
            return true;
        }

        return (normalizedPostalCode.Length == 4
                && IsAsciiDigits(normalizedPostalCode))
            || (normalizedPostalCode.Length == 5
                && char.IsAsciiLetter(normalizedPostalCode[0])
                && IsAsciiDigits(normalizedPostalCode[1..]))
            || (normalizedPostalCode.Length == 8
                && char.IsAsciiLetter(normalizedPostalCode[0])
                && IsAsciiDigits(normalizedPostalCode.Substring(1, 4))
                && normalizedPostalCode[5..].All(char.IsAsciiLetter));
    }

    private static bool IsAsciiDigits(string value) =>
        value.All(char.IsAsciiDigit);
}
