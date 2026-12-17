using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PostalCodes.Core;

public sealed class WikipediaPostalTableAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "wikipedia-postal-table";

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var countries = request.Countries.Count == 0
            ? manifest.Countries
            : request.Countries;
        var supported = manifest.Countries
            .Intersect(countries, StringComparer.OrdinalIgnoreCase)
            .SingleOrDefault()
            ?? throw new ArgumentException(
                $"Manifest '{manifest.Id}' does not support the requested country.");
        var pageUrl = GetRequiredSetting(manifest, "pageUrl");
        var codeRegex = new Regex(
            GetRequiredSetting(manifest, "codeRegex"),
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
        using var response = await httpClient.GetAsync(pageUrl, cancellationToken);
        response.EnsureSuccessStatusCode();
        var text = await response.Content.ReadAsStringAsync(cancellationToken);
        var retrieved = DateTimeOffset.UtcNow;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in text.Split('\n'))
        {
            var matches = codeRegex.Matches(line);
            for (var index = 0; index < matches.Count; index++)
            {
                var match = matches[index];
                var code = PostalCodeValidator.NormalizePostalCode(match.Value);
                if (code.Length == 0 || !seen.Add(code)) continue;
                var end = index + 1 < matches.Count
                    ? matches[index + 1].Index
                    : line.Length;
                var cityText = line[(match.Index + match.Length)..end];
                if (cityText.StartsWith(" || ", StringComparison.Ordinal))
                    cityText = cityText[4..];
                else
                    cityText = cityText.TrimStart(' ', '|');
                var city = CleanWikiMarkup(cityText);
                yield return new PostalCodeRecord
                {
                    CountryIso = supported.ToUpperInvariant(),
                    PostalCode = match.Value.Trim(),
                    PostalCodeNormalized = code,
                    City = string.IsNullOrWhiteSpace(city) ? null : city,
                    SourceRecordKey = Convert.ToHexString(SHA256.HashData(
                        Encoding.UTF8.GetBytes(
                            $"{supported}|{code}|{manifest.Url}"))),
                    SourceUrl = manifest.Url ?? pageUrl,
                    RetrievedAtUtc = retrieved
                };
            }
        }
        if (seen.Count == 0)
            throw new InvalidDataException(
                $"Wikipedia page '{pageUrl}' yielded no codes for '{manifest.Id}'.");
    }

    private static string GetRequiredSetting(SourceManifest manifest, string name) =>
        manifest.Settings.TryGetValue(name, out var value)
        && !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidDataException(
                $"Manifest '{manifest.Id}' requires setting '{name}'.");

    private static string CleanWikiMarkup(string value)
    {
        value = Regex.Replace(value, @"\[\[[^|\]]+\|([^\]]+)\]\]", "$1");
        value = Regex.Replace(value, @"\[\[|\]\]|'''|''", "");
        value = Regex.Replace(value, @"<ref\b.*?(</ref>|$)", "");
        value = value.Replace("{{", "", StringComparison.Ordinal)
            .Replace("}}", "", StringComparison.Ordinal);
        return value.Trim(' ', '|', '\r', '\n', '.');
    }
}
