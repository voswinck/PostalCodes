using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class DoogalPostcodeAdapter : ISourceAdapter
{
    public const string Name = "doogal-postcodes";
    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (!manifest.Settings.TryGetValue("archive", out var archivePath) || !File.Exists(archivePath))
            throw new FileNotFoundException("Supply a local Doogal postcodes ZIP using --archive.");
        var path = Path.GetFullPath(archivePath);
        await using var input = File.OpenRead(path);
        var hash = Convert.ToHexString(await SHA256.HashDataAsync(input, cancellationToken));
        input.Position = 0;
        using var archive = new ZipArchive(input, ZipArchiveMode.Read, leaveOpen: true);
        var entry = archive.Entries.SingleOrDefault(item =>
                item.FullName.Equals("postcodes.csv", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("Doogal archive must contain postcodes.csv.");
        var sourceUrl = manifest.Url
            ?? throw new InvalidDataException("The Doogal source manifest must contain a source URL.");
        var retrievedAtUtc = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        var countries = request.Countries.Count == 0
            ? null
            : request.Countries.ToHashSet(StringComparer.OrdinalIgnoreCase);
        long active = 0;
        await using var stream = entry.Open();
        foreach (var row in DoogalPostcodeParser.ReadPostalCodeRows(stream))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!row.InUse) continue;
            var identity = ResolveCountry(row.Postcode, row.Country);
            if (countries is not null && !countries.Contains(identity.CountryIso)) continue;
            active++;
            yield return ToRecord(row, identity, sourceUrl, retrievedAtUtc);
        }

        if (active == 0) throw new InvalidDataException("Doogal archive contains no active postcode rows.");
        Console.WriteLine($"Doogal active units: {active:N0}; SHA-256 {hash}");
    }

    internal static PostalCodeRecord ToRecord(
        DoogalPostalCodeRow row,
        (string CountryIso, string? StateIso) identity,
        string sourceUrl,
        DateTimeOffset retrievedAtUtc)
    {
        var latitude = ValidCoordinate(row.Latitude, 49, 61.8m) ? row.Latitude : null;
        var longitude = ValidCoordinate(row.Longitude, -9, 3) ? row.Longitude : null;
        return new PostalCodeRecord
        {
            CountryIso = identity.CountryIso,
            StateIso = identity.StateIso,
            PostalCode = row.Postcode.Insert(row.Postcode.Length - 3, " "),
            PostalCodeNormalized = row.Postcode,
            City = row.BuiltUpArea ?? row.District,
            SuburbOrAddress = row.Road,
            Latitude = latitude,
            Longitude = longitude,
            StatKey = row.StatKey,
            Population = row.Population,
            CountryCallingCode = "+44",
            Admin1Name = row.Country,
            Admin2Code = row.DistrictCode,
            Admin2Name = row.District,
            Admin3Code = row.WardCode,
            Admin3Name = row.Ward,
            CoordinateSource = latitude.HasValue && longitude.HasValue
                ? "Doogal ONSPD-derived postcode coordinate"
                : null,
            SourceRecordKey = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(row.Postcode))),
            SourceUrl = sourceUrl,
            RetrievedAtUtc = retrievedAtUtc
        };
    }

    internal static (string CountryIso, string? StateIso) ResolveCountry(
        string postcode, string? sourceCountry)
    {
        if (postcode.StartsWith("GY", StringComparison.Ordinal)) return ("GG", null);
        if (postcode.StartsWith("JE", StringComparison.Ordinal)) return ("JE", null);
        if (postcode.StartsWith("IM", StringComparison.Ordinal)) return ("IM", null);
        if (postcode.StartsWith("BF", StringComparison.Ordinal)) return ("GB", null);
        var state = sourceCountry switch
        {
            "England" => "GB-ENG",
            "Scotland" => "GB-SCT",
            "Wales" => "GB-WLS",
            "Northern Ireland" => "GB-NIR",
            _ => null
        };
        if (state is null)
            throw new InvalidDataException($"Doogal postcode {postcode} has unsupported country '{sourceCountry}'.");
        return ("GB", state);
    }

    private static bool ValidCoordinate(decimal? value, decimal minimum, decimal maximum) =>
        value.HasValue && value >= minimum && value <= maximum;
}
