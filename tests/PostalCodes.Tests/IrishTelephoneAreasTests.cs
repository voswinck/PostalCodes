using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class IrishTelephoneAreasTests
{
    [Theory]
    [InlineData("Dublin 6W", "1")]
    [InlineData("Dublin city and suburbs", "1")]
    [InlineData("Cork city southside", "21")]
    [InlineData("Carrick On Shannon", "71")]
    [InlineData("Arklow", "402")]
    [InlineData("Thurles", "504")]
    [InlineData("Athlone", "90")]
    public void FindsGeographicCodesWithoutTrunkZero(string place, string expected) =>
        IrishTelephoneAreas.FindCodes(place).Should().Equal(expected);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Dublin Airport")]
    [InlineData("Dublin 99")]
    [InlineData("Dublin 7W")]
    [InlineData("Dunboyne")]
    public void DoesNotGuessUnlistedPlaces(string? place) =>
        IrishTelephoneAreas.FindCodes(place).Should().BeEmpty();

    [Fact]
    public void CombinesAndDeduplicatesEvidenceWithoutHidingConflicts()
    {
        IrishTelephoneAreas.FindCodes(["Athlone", "Athlone", "Galway"])
            .Should().Equal("90", "91");
    }

    [Fact]
    public void DoesNotIncludeNorthernIrelandAccessOrMobileCodes()
    {
        IrishTelephoneAreas.PlacesByCode.Keys.Should().NotContain(["48", "83", "85", "86", "87", "89"]);
    }
}
