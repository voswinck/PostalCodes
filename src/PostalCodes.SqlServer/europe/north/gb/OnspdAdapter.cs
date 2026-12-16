using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class OnspdAdapter : ISourceAdapter
{
    public const string Name = "onspd-uk";
    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (!manifest.Settings.TryGetValue("archive", out var archivePath) || !File.Exists(archivePath))
            throw new FileNotFoundException("Supply a local ONSPD ZIP using --archive.");
        var path = Path.GetFullPath(archivePath);
        await using var input = File.OpenRead(path);
        var hash = Convert.ToHexString(await SHA256.HashDataAsync(input, cancellationToken));
        input.Position = 0;
        using var archive = new ZipArchive(input, ZipArchiveMode.Read, leaveOpen: true);
        var entries = archive.Entries.Where(entry =>
                entry.FullName.StartsWith("Data/multi_csv/ONSPD_FEB_2026_UK_",
                    StringComparison.OrdinalIgnoreCase)
                && entry.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            .OrderBy(entry => entry.Name, StringComparer.Ordinal)
            .ToArray();
        if (entries.Length == 0)
            throw new InvalidDataException("ONSPD archive contains no split postcode CSV files.");
        var sourceUrl = manifest.Url
            ?? throw new InvalidDataException("The ONSPD source manifest must contain a source URL.");
        var retrievedAtUtc = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        var countries = request.Countries.Count == 0
            ? null
            : request.Countries.ToHashSet(StringComparer.OrdinalIgnoreCase);
        long active = 0;
        foreach (var entry in entries)
        {
            await using var stream = entry.Open();
            foreach (var row in OnspdPostcodeParser.Parse(stream))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var identity = ResolveCountry(row.PostalCode, row.CountryCode);
                if (countries is not null && !countries.Contains(identity.CountryIso)) continue;
                active++;
                yield return ToRecord(row, identity, sourceUrl, retrievedAtUtc);
            }
        }

        if (active == 0) throw new InvalidDataException("ONSPD archive contains no active postcode rows.");
        Console.WriteLine($"ONSPD active units: {active:N0}; SHA-256 {hash}");
    }

    internal static PostalCodeRecord ToRecord(
        OnspdPostcodeRow row,
        (string CountryIso, string? StateIso) identity,
        string sourceUrl,
        DateTimeOffset retrievedAtUtc)
    {
        var normalized = PostalCodeValidator.NormalizePostalCode(row.PostalCode);
        return new PostalCodeRecord
        {
            CountryIso = identity.CountryIso,
            StateIso = identity.StateIso,
            PostalCode = row.PostalCode,
            PostalCodeNormalized = normalized,
            Latitude = row.Latitude,
            Longitude = row.Longitude,
            StatKey = row.StatKey,
            CountryCallingCode = "+44",
            Admin1Code = row.CountryCode,
            Admin2Code = row.DistrictCode,
            Admin3Code = row.WardCode,
            CoordinateAccuracy = row.CoordinateQuality,
            CoordinateSource = row.Latitude.HasValue
                ? $"ONSPD February 2026 grid indicator {row.CoordinateQuality}"
                : "ONSPD February 2026 coordinate unavailable",
            SourceRecordKey = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(normalized))),
            SourceUrl = sourceUrl,
            RetrievedAtUtc = retrievedAtUtc
        };
    }

    internal static (string CountryIso, string? StateIso) ResolveCountry(
        string postcode, string countryCode)
    {
        if (postcode.StartsWith("GY", StringComparison.OrdinalIgnoreCase)) return ("GG", null);
        if (postcode.StartsWith("JE", StringComparison.OrdinalIgnoreCase)) return ("JE", null);
        if (postcode.StartsWith("IM", StringComparison.OrdinalIgnoreCase)) return ("IM", null);
        var state = countryCode switch
        {
            "E92000001" => "GB-ENG",
            "S92000003" => "GB-SCT",
            "W92000004" => "GB-WLS",
            "N92000002" => "GB-NIR",
            _ => null
        };
        if (state is null)
            throw new InvalidDataException($"ONSPD postcode {postcode} has unsupported country code '{countryCode}'.");
        return ("GB", state);
    }
}
