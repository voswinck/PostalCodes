namespace PostalCodes.Core;

public static class FrenchTelephoneZoneResolver
{
    public static string? Resolve(string? regionCode, string? departmentCode)
    {
        if (string.IsNullOrWhiteSpace(regionCode))
        {
            return null;
        }

        regionCode = regionCode.Trim();
        departmentCode = departmentCode?.Trim();
        return regionCode switch
        {
            "11" => "1",
            "24" or "28" or "52" or "53" or "04" or "06" => "2",
            "27" or "32" or "44" => "3",
            "84" or "93" or "94" => "4",
            "75" or "01" or "02" or "03" => "5",
            "76" when departmentCode is "09" or "12" or "31" or "32"
                or "46" or "65" or "81" or "82" => "5",
            "76" when departmentCode is "11" or "30" or "34" or "48" or "66" => "4",
            _ => null
        };
    }
}
