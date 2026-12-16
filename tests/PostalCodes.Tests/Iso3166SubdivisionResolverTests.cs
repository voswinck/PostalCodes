using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class Iso3166SubdivisionResolverTests
{
    [Fact]
    public void ResolvesCodesAndNormalizedNamesWithoutGuessingAmbiguity()
    {
        const string json = """
            {
              "3166-2": [
                { "code": "GB-ENG", "name": "England", "type": "Country" },
                { "code": "US-CA", "name": "California", "type": "State" },
                { "code": "US-FL", "name": "Florida", "type": "State" }
              ]
            }
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var resolver = Iso3166SubdivisionResolver.Parse(stream);

        resolver.Resolve("GB", "ENG", "England").Should().Be("GB-ENG");
        resolver.Resolve("US", "CA", "California").Should().Be("US-CA");
        resolver.Resolve("US", "unknown", "Florída").Should().Be("US-FL");
        resolver.Resolve("US", "unknown", null).Should().BeNull();
    }

    [Fact]
    public void EmbeddedResolverContainsRepresentativeCountries()
    {
        Iso3166SubdivisionResolver.Default.Resolve("CH", "VD", "Vaud")
            .Should().Be("CH-VD");
        Iso3166SubdivisionResolver.Default.Resolve("JP", "13", "Tokyo")
            .Should().Be("JP-13");
        Iso3166SubdivisionResolver.Default.Resolve("NA", "KH", "Khomas")
            .Should().Be("NA-KH");
    }
}
