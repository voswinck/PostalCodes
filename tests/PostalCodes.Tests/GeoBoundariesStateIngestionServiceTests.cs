using FluentAssertions;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class GeoBoundariesStateIngestionServiceTests
{
    [Theory]
    [InlineData("780006B34708550650195", "EC-H", "Cotopaxi", "EC-X")]
    [InlineData("780006B46353723731382", "EC-H", "Chimborazo", "EC-H")]
    [InlineData("new-feature", "EC-H", "Cotopaxi", "EC-H")]
    [InlineData("780006B34708550650195", "EC-H", "Chimborazo", "EC-H")]
    public void CorrectsOnlyReviewedEcuadorCotopaxiFeature(
        string id, string iso, string name, string expected)
    {
        GeoBoundariesStateIngestionService.ResolveBoundaryState("EC", iso, name, id)
            .Should().Be(expected);
    }

    [Theory]
    [InlineData("21999144B47767551937161", "EE-44", "Ida-Viru maakond", "EE-45")]
    [InlineData("21999144B65964655866417", "EE-49", "Jõgeva maakond", "EE-50")]
    [InlineData("21999144B6110370050072", "EE-51", "Järva maakond", "EE-52")]
    [InlineData("21999144B44966158001622", "EE-57", "Lääne maakond", "EE-56")]
    [InlineData("21999144B8345617572164", "EE-59", "Lääne-Viru maakond", "EE-60")]
    [InlineData("21999144B96472367616426", "EE-65", "Põlva maakond", "EE-64")]
    [InlineData("21999144B29728943841955", "EE-67", "Pärnu maakond", "EE-68")]
    [InlineData("21999144B63985624838258", "EE-70", "Rapla maakond", "EE-71")]
    [InlineData("21999144B18638129154840", "EE-78", "Tartu maakond", "EE-79")]
    [InlineData("21999144B24079073744872", "EE-82", "Valga maakond", "EE-81")]
    [InlineData("21999144B65356680713058", "EE-86", "Võru maakond", "EE-87")]
    [InlineData("new-feature", "EE-44", "Ida-Viru maakond", null)]
    [InlineData("21999144B47767551937161", "EE-44", "Valga maakond", null)]
    [InlineData("21999144B47767551937161", "EE-37", "Ida-Viru maakond", "EE-37")]
    public void MapsOnlyReviewedEstonianBoundaryFeatures(
        string id, string iso, string name, string? expected)
    {
        GeoBoundariesStateIngestionService.ResolveBoundaryState("EE", iso, name, id)
            .Should().Be(expected);
    }

    [Theory]
    [InlineData("AR", null, "Entre Rios", "28365195B65402306678747", "AR-B")]
    [InlineData("AR", null, "Buenos Aires", "28365195B2662660213544", "AR-E")]
    [InlineData("AR", null, "La Roja", "28365195B72583408220290", "AR-F")]
    [InlineData("AR", null, "Buenos Aires", "new-feature", "AR-B")]
    [InlineData("AR", null, "Buenos Aires", "28365195B65402306678747", "AR-B")]
    [InlineData("AR", "AR-E", "Entre Rios", "28365195B65402306678747", "AR-E")]
    [InlineData("AR", null, "La Roja", "new-feature", null)]
    public void ResolvesKnownArgentinaBoundaryErrorsWithoutChangingOtherFeatures(
        string country, string? iso, string? name, string? id, string? expected)
    {
        GeoBoundariesStateIngestionService.ResolveBoundaryState(country, iso, name, id)
            .Should().Be(expected);
    }

    [Theory]
    [InlineData("17162690B9130125042960", "PL-DS", "Lower Silesian Voivodeship", "PL-02")]
    [InlineData("17162690B37876665907262", "PL-KP", "Kuyavian-Pomeranian Voivodeship", "PL-04")]
    [InlineData("17162690B69262761487853", "PL-LU", "Lublin Voivodeship", "PL-06")]
    [InlineData("17162690B87710404837799", "PL-LB", "Lubusz Voivodeship", "PL-08")]
    [InlineData("17162690B86810837764805", "PL-LD", "Łódź Voivodeship", "PL-10")]
    [InlineData("17162690B67655395900928", "PL-MA", "Lesser Poland Voivodeship", "PL-12")]
    [InlineData("17162690B84565288021286", "PL-MZ", "Masovian Voivodeship", "PL-14")]
    [InlineData("17162690B67719337891950", "PL-OP", "Opole Voivodeship", "PL-16")]
    [InlineData("17162690B44985096553766", "PL-PK", "Subcarpathian Voivodeship", "PL-18")]
    [InlineData("17162690B23777949290372", "PL-PD", "Podlaskie Voivodeship", "PL-20")]
    [InlineData("17162690B77437931625010", "PL-PM", "Pomeranian Voivodeship", "PL-22")]
    [InlineData("17162690B16879770934003", "PL-SL", "Silesian Voivodeship", "PL-24")]
    [InlineData("17162690B20834640531728", "PL-SK", "Świętokrzyskie Voivodeship", "PL-26")]
    [InlineData("17162690B18723007704312", "PL-WN", "Warmian-Masurian Voivodeship", "PL-28")]
    [InlineData("17162690B71775569625336", "PL-WP", "Greater Poland Voivodeship", "PL-30")]
    [InlineData("17162690B34878575347312", "PL-ZP", "West Pomeranian Voivodeship", "PL-32")]
    [InlineData("new-feature", "PL-MZ", "Masovian Voivodeship", null)]
    [InlineData("17162690B84565288021286", "PL-MZ", "Lublin Voivodeship", null)]
    [InlineData("17162690B84565288021286", "PL-06", "Masovian Voivodeship", "PL-06")]
    public void MapsOnlyReviewedPolishBoundaryFeatures(
        string id, string iso, string name, string? expected)
    {
        GeoBoundariesStateIngestionService.ResolveBoundaryState("PL", iso, name, id)
            .Should().Be(expected);
    }
}
