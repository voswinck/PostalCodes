using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class SourceManifestLoaderTests : IDisposable
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        $"postalcodes-tests-{Guid.NewGuid():N}");

    public SourceManifestLoaderTests()
    {
        Directory.CreateDirectory(_directory);
    }

    [Fact]
    public void Load_ReadsExpectedManifestFields()
    {
        var path = Path.Combine(_directory, "source.yml");
        File.WriteAllText(
            path,
            """
            id: test-source
            name: Test Source
            adapter: test-adapter
            countries:
              - US
            settings:
              baseUrl: https://example.test/
            """);

        var manifest = SourceManifestLoader.Load(path);

        manifest.Id.Should().Be("test-source");
        manifest.Countries.Should().ContainSingle().Which.Should().Be("US");
        manifest.Settings["baseUrl"].Should().Be("https://example.test/");
    }

    [Fact]
    public void Load_RejectsInvalidCountryCode()
    {
        var path = Path.Combine(_directory, "source.yml");
        File.WriteAllText(
            path,
            """
            id: test-source
            name: Test Source
            adapter: test-adapter
            countries: [USA]
            """);

        var action = () => SourceManifestLoader.Load(path);

        action.Should().Throw<InvalidDataException>()
            .WithMessage("*Invalid ISO country*");
    }

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }
}
