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
}
