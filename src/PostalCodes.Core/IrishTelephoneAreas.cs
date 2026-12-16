namespace PostalCodes.Core;

public static class IrishTelephoneAreas
{
    public static IReadOnlyDictionary<string, string[]> PlacesByCode { get; } =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["1"] = ["Dublin"],
            ["21"] = ["Cork", "Kinsale"],
            ["22"] = ["Mallow"],
            ["23"] = ["Bandon"],
            ["24"] = ["Youghal"],
            ["25"] = ["Fermoy"],
            ["26"] = ["Macroom"],
            ["27"] = ["Bantry"],
            ["28"] = ["Skibbereen"],
            ["29"] = ["Kanturk"],
            ["402"] = ["Arklow"],
            ["404"] = ["Wicklow"],
            ["41"] = ["Drogheda", "Ardee", "Duleek"],
            ["42"] = ["Dundalk", "Carrickmacross", "Castleblayney"],
            ["43"] = ["Longford", "Granard"],
            ["44"] = ["Mullingar", "Kinnegad", "Castlepollard", "Tyrrellspass"],
            ["45"] = ["Naas", "Newbridge", "Kildare", "Curragh"],
            ["46"] = ["Navan", "Kells", "Trim", "Edenderry", "Enfield"],
            ["47"] = ["Monaghan", "Clones"],
            ["49"] = ["Cavan", "Cootehill", "Oldcastle", "Belturbet"],
            ["504"] = ["Thurles", "Templemore"],
            ["505"] = ["Roscrea"],
            ["51"] = ["Waterford", "Carrick-on-Suir", "New Ross", "Kilmacthomas"],
            ["52"] = ["Clonmel", "Cahir", "Killenaule", "Fethard"],
            ["53"] = ["Wexford", "Enniscorthy", "Ferns", "Gorey"],
            ["56"] = ["Kilkenny", "Castlecomer", "Freshford", "Urlingford", "Gortnahoe"],
            ["57"] = ["Portlaoise", "Abbeyleix", "Tullamore", "Birr"],
            ["58"] = ["Dungarvan"],
            ["59"] = ["Carlow", "Bagenalstown", "Muine Bheag", "Athy", "Baltinglass"],
            ["61"] = ["Limerick", "Shannon", "Scariff"],
            ["62"] = ["Tipperary", "Cashel"],
            ["63"] = ["Charleville", "Rathluirc"],
            ["64"] = ["Killarney", "Rathmore"],
            ["65"] = ["Ennis", "Ennistymon", "Kilrush"],
            ["66"] = ["Tralee", "Dingle", "Castleisland", "Killorglin", "Cahersiveen", "Cahirciveen"],
            ["67"] = ["Nenagh"],
            ["68"] = ["Listowel"],
            ["69"] = ["Newcastle West"],
            ["71"] = ["Sligo", "Manorhamilton", "Carrick-on-Shannon"],
            ["74"] = ["Letterkenny", "Donegal", "Dungloe", "Buncrana"],
            ["90"] = ["Athlone", "Ballinasloe", "Portumna", "Roscommon"],
            ["91"] = ["Galway", "Gort", "Loughrea"],
            ["93"] = ["Tuam"],
            ["94"] = ["Castlebar", "Claremorris", "Castlerea", "Ballinrobe"],
            ["95"] = ["Clifden"],
            ["96"] = ["Ballina"],
            ["97"] = ["Belmullet"],
            ["98"] = ["Westport"],
            ["99"] = ["Cill Rónáin", "Kilronan"]
        };

    private static readonly IReadOnlyDictionary<string, string[]> CodesByPlace = PlacesByCode
        .SelectMany(entry => entry.Value.Select(place => (entry.Key, Place: GeographicMatcher.NormalizePlaceName(place))))
        .GroupBy(entry => entry.Place, StringComparer.Ordinal)
        .ToDictionary(
            group => group.Key,
            group => group.Select(entry => entry.Key).Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal).ToArray(),
            StringComparer.Ordinal);

    public static IReadOnlyList<string> FindCodes(string? place)
    {
        var normalized = GeographicMatcher.NormalizePlaceName(place ?? string.Empty);
        normalized = normalized switch
        {
            "DUBLINCITYANDSUBURBS" => "DUBLIN",
            "CORKCITYANDSUBURBS" or "CORKCITYNORTHSIDE" or "CORKCITYSOUTHSIDE" => "CORK",
            "GALWAYCITYANDSUBURBS" => "GALWAY",
            "LIMERICKCITYANDSUBURBS" => "LIMERICK",
            "WATERFORDCITYANDSUBURBS" => "WATERFORD",
            _ => normalized
        };
        if (normalized.StartsWith("DUBLIN", StringComparison.Ordinal)
            && normalized.Length > 6)
        {
            var district = normalized.AsSpan(6);
            var hasWestSuffix = district[^1] == 'W';
            if (hasWestSuffix)
            {
                district = district[..^1];
            }

            if (!district.IsEmpty
                && int.TryParse(district, out var number)
                && number is >= 1 and <= 24
                && number is not (19 or 21 or 23)
                && (!hasWestSuffix || number == 6))
            {
                normalized = "DUBLIN";
            }
        }

        return CodesByPlace.TryGetValue(normalized, out var codes) ? codes : [];
    }

    public static IReadOnlyList<string> FindCodes(IEnumerable<string?> places) =>
        places.SelectMany(FindCodes).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).ToArray();
}
