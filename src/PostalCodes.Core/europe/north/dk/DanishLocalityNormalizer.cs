namespace PostalCodes.Core;

public static class DanishLocalityNormalizer
{
    public static string? NormalizeCity(string? city)
    {
        if (string.IsNullOrWhiteSpace(city)) return null;
        return city.Trim().Equals("Copenhagen", StringComparison.OrdinalIgnoreCase)
            ? "København"
            : city.Trim() switch
            {
                var value when value.Equals(
                    "Copenhagen K", StringComparison.OrdinalIgnoreCase) => "København K",
                var value when value.Equals(
                    "Copenhagen V", StringComparison.OrdinalIgnoreCase) => "København V",
                var value when value.Equals(
                    "Copenhagen N", StringComparison.OrdinalIgnoreCase) => "København N",
                var value when value.Equals(
                    "Copenhagen S", StringComparison.OrdinalIgnoreCase) => "København S",
                var value when value.Equals(
                    "Copenhagen Ø", StringComparison.OrdinalIgnoreCase) => "København Ø",
                var value when value.StartsWith(
                    "Copenhagen Municipality", StringComparison.OrdinalIgnoreCase) =>
                    "Københavns Kommune",
                _ => city.Trim()
            };
    }
}
