using FluentAssertions;

namespace PostalCodes.Tests;

public sealed class GlobalSourceCatalogTests
{
    [Fact]
    public void CountryStrategiesCoverEveryRequestedField()
    {
        var root = FindRepositoryRoot();
        var inventory = File.ReadAllLines(
                Path.Combine(root, "sources", "international", "country-inventory.csv"),
                System.Text.Encoding.UTF8)
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();
        var required = new[]
        {
            "### Leading city/place name",
            "### Best-fit ISO-3166-2 StateIso",
            "### Latitude and longitude",
            "### Telephone area codes",
            "### Population and ambiguous place names"
        };

        var missing = new List<string>();
        foreach (var line in inventory)
        {
            var cells = ParseCsv(line);
            if (cells.Count < 3) throw new InvalidDataException("Invalid country inventory row.");
            var path = Path.Combine(
                new[] { root, "sources" }.Concat(cells[2].Split('/')).ToArray());
            var readme = Path.Combine(path, "README.md");
            if (!File.Exists(readme))
            {
                missing.Add(readme);
                continue;
            }

            var text = File.ReadAllText(readme);
            text.Should().NotContain("Retrieval: Research pending");
            text.Should().Contain("## Free/global reference sources");
            text.Should().Contain("### Executed ingestion commands");
            text.Should().Contain("## Country navigation");
            text.Should().Contain("## Top 10 canonical postal-code records");
            text.Should().Contain("| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |");
            missing.AddRange(required.Where(heading =>
                !text.Contains(heading, StringComparison.Ordinal))
                .Select(heading => $"{readme}: {heading}"));
            if (cells[4] != "none")
            {
                var candidateSection = text
                    .Split("## Verified source candidates", StringSplitOptions.None)
                    .Skip(1)
                    .FirstOrDefault()?
                    .Split("## Recommended starting point", StringSplitOptions.None)
                    .FirstOrDefault();
                var candidates = candidateSection?
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Count(line => line.StartsWith("| ", StringComparison.Ordinal)
                        && !line.StartsWith("| ID ", StringComparison.Ordinal)
                        && !line.StartsWith("|---", StringComparison.Ordinal)) ?? 0;
                if (candidates < 5)
                    missing.Add($"{readme}: expected at least 5 source candidates, found {candidates}");
            }
        }

        inventory.Should().HaveCount(184);
        missing.Should().BeEmpty();
    }

    [Fact]
    public void GermanyDocumentsAndPersistsAllImplementedEnrichmentPaths()
    {
        var text = File.ReadAllText(Path.Combine(
            FindRepositoryRoot(), "sources", "europe", "central", "de", "README.md"));

        text.Should().Contain("ingest-de-references");
        text.Should().Contain("ingest-de-area-codes");
        text.Should().Contain("resolve-de-plz-cities");
        text.Should().Contain("ingest-postal-codes-net");
        text.Should().Contain("ingest-wikipedia-enclaves");
        text.Should().Contain("run --source wikidata-postal");
        text.Should().NotContain("GeoNames places skipped");
    }

    [Fact]
    public void GlobalFreeSourceCoverageMatchesVerifiedDirectory()
    {
        var root = FindRepositoryRoot();
        var rows = File.ReadAllLines(
                Path.Combine(root, "sources", "international", "global-source-coverage.csv"))
            .Skip(1)
            .Select(ParseCsv)
            .ToArray();

        rows.Should().HaveCount(184);
        rows.Count(row => row[2].Length > 0).Should().Be(119);
        rows.Count(row => row[4].Length > 0).Should().Be(4);
        rows.Should().OnlyContain(row =>
            row[6] == "https://datahub.io/collections/postal-codes-datasets");
    }

    [Fact]
    public void MarkdownDoesNotContainKnownMojibake()
    {
        var root = FindRepositoryRoot();
        var markers = new[]
        {
            "Ã", "Â", "â€", "Ð", "Ñ", "É™", "È™",
            "Æ°", "Æ¡", "Å¡", "Å¾", "ÄŒ", "Äœ", "\uFFFD"
        };
        var failures = Directory.EnumerateFiles(
                root, "*.md", SearchOption.AllDirectories)
            .Where(path =>
                path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                    == false
                && path.Contains(
                    $"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                    == false)
            .SelectMany(path =>
            {
                var bytes = File.ReadAllBytes(path);
                var text = new System.Text.UTF8Encoding(
                    encoderShouldEmitUTF8Identifier: false,
                    throwOnInvalidBytes: true).GetString(bytes);
                return markers
                    .Where(marker => text.Contains(marker, StringComparison.Ordinal))
                    .Select(marker => $"{path}: {marker}")
                    .Concat(text.Any(character => char.IsControl(character)
                                                  && character is not '\r' and not '\n' and not '\t')
                        ? new[] { $"{path}: control character" }
                        : Array.Empty<string>());
            })
            .ToArray();

        failures.Should().BeEmpty();
    }

    private static List<string> ParseCsv(string line)
    {
        var fields = new List<string>();
        var value = new System.Text.StringBuilder();
        var quoted = false;
        foreach (var character in line)
        {
            if (character == '"')
            {
                quoted = !quoted;
            }
            else if (character == ',' && !quoted)
            {
                fields.Add(value.ToString());
                value.Clear();
            }
            else
            {
                value.Append(character);
            }
        }

        if (quoted) throw new InvalidDataException("Unterminated CSV field.");
        fields.Add(value.ToString());
        return fields;
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "PostalCodes.sln")))
                return directory.FullName;
            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Repository root was not found.");
    }
}
