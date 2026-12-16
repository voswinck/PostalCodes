using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PostalCodes.Core;

public sealed class SourceManifest
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Adapter { get; init; }
    public string? Description { get; init; }
    public string? Provider { get; init; }
    public string? Url { get; init; }
    public string? Documentation { get; init; }
    public string? License { get; init; }
    public string? Attribution { get; init; }
    public int Priority { get; init; } = 100;
    public bool Enabled { get; init; } = true;
    public List<string> Countries { get; init; } = [];
    public List<string> ExcludeCountries { get; init; } = [];
    public Dictionary<string, string> Settings { get; init; } = [];
}

public static class SourceManifestLoader
{
    public static SourceManifest Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Source manifest was not found.", path);
        }

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var manifest = deserializer.Deserialize<SourceManifest>(File.ReadAllText(path));
        Validate(manifest, path);
        return manifest;
    }

    public static IReadOnlyDictionary<string, SourceManifest> LoadDirectory(string directory)
    {
        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException($"Source manifest directory was not found: {directory}");
        }

        return Directory.EnumerateFiles(directory, "*.yml", SearchOption.AllDirectories)
            .Concat(Directory.EnumerateFiles(directory, "*.yaml", SearchOption.AllDirectories))
            .Select(Load)
            .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);
    }

    private static void Validate(SourceManifest manifest, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifest.Id, nameof(manifest.Id));
        ArgumentException.ThrowIfNullOrWhiteSpace(manifest.Name, nameof(manifest.Name));
        ArgumentException.ThrowIfNullOrWhiteSpace(manifest.Adapter, nameof(manifest.Adapter));

        var invalidCountry = manifest.Countries
            .Concat(manifest.ExcludeCountries)
            .FirstOrDefault(x => x.Length != 2 || !x.All(char.IsLetter));

        if (invalidCountry is not null)
        {
            throw new InvalidDataException(
                $"Invalid ISO country '{invalidCountry}' in source manifest '{path}'.");
        }
    }
}
