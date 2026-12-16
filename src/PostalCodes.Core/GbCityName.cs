namespace PostalCodes.Core;

public static class GbCityName
{
    public static bool IsUsable(string? city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return false;
        }

        var trimmed = city.Trim();
        return !trimmed.Contains(',')
            && !trimmed.Contains('/')
            && !trimmed.EndsWith(" ward", StringComparison.OrdinalIgnoreCase);
    }
}
