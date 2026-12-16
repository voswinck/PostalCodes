using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class PlzPostleitzahlParserTests
{
    private const string Html = """
        <div class="row-fluid"><div class="span3">PLZ:</div><div class="span6">01264 </div></div>
        <div class="row-fluid"><div class="span3">Ort:</div><div class="span3">Dresden</div></div>
        <div class="row-fluid"><div class="span3">Bundesland:</div><div class="span6">Sachsen</div></div>
        <div class="row-fluid"><div class="span3">Land:</div><div class="span6">Deutschland</div></div>
        """;

    [Fact]
    public void ExtractsOrtForMatchingPostcodeNotBundesland()
    {
        PlzPostleitzahlParser.ParseCity(Html, "01264").Should().Be("Dresden");
    }

    [Fact]
    public void DecodesEntitiesAndNormalizesWhitespaceInsideOrt()
    {
        var html = Html.Replace("Dresden", "<a>M&#252;nchen &amp;\n Umgebung</a>");

        PlzPostleitzahlParser.ParseCity(html, "01264").Should().Be("M\u00fcnchen & Umgebung");
    }

    [Theory]
    [InlineData("Ort:", "Other:")]
    [InlineData("PLZ:", "Other:")]
    [InlineData("Dresden", " ")]
    [InlineData("Dresden", "-")]
    public void MissingPostcodeOrOrtDoesNotCreateACorrection(string oldValue, string newValue)
    {
        PlzPostleitzahlParser.ParseCity(Html.Replace(oldValue, newValue), "01264").Should().BeNull();
    }

    [Fact]
    public void RejectsPageForAnotherPostcode()
    {
        var action = () => PlzPostleitzahlParser.ParseCity(Html.Replace("01264", "01265"), "01264");

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void RejectsForeignCountry()
    {
        var action = () => PlzPostleitzahlParser.ParseCity(Html.Replace("Deutschland", "Schweiz"), "01264");

        action.Should().Throw<InvalidDataException>();
    }

    [Fact]
    public void RejectsConflictingOrtValues()
    {
        var action = () => PlzPostleitzahlParser.ParseCity(
            Html + "<div class='row-fluid'><div class='span3'>Ort:</div><div class='span3'>Other</div></div>", "01264");

        action.Should().Throw<InvalidDataException>();
    }
}
