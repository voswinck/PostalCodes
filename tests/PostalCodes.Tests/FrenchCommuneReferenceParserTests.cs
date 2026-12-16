using System.Text;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class FrenchCommuneReferenceParserTests
{
    [Fact]
    public void ParseAndMerge_PreservesManyToManyPostalAssociations()
    {
        const string laPoste =
            "#Code_commune_INSEE;Nom_de_la_commune;Code_postal;Libellé_d_acheminement;Ligne_5\n"
            + "01081;CHAMPFROMIER;01410;CHAMPFROMIER;\n"
            + "39274;LAJOUX;01410;LAJOUX;\n"
            + "39274;LAJOUX;39310;LAJOUX;\n";
        const string cog =
            "\"TYPECOM\",\"COM\",\"REG\",\"DEP\",\"CTCD\",\"ARR\",\"TNCC\",\"NCC\",\"NCCENR\","
            + "\"LIBELLE\",\"CAN\",\"COMPARENT\"\n"
            + "\"COM\",\"01081\",\"84\",\"01\",\"01D\",\"012\",\"5\",\"CHAMPFROMIER\","
            + "\"Champfromier\",\"Champfromier\",\"0104\",\"\"\n"
            + "\"COM\",\"39274\",\"27\",\"39\",\"39D\",\"393\",\"5\",\"LAJOUX\","
            + "\"Lajoux\",\"Lajoux\",\"3908\",\"\"\n";
        const string population =
            "\"GEO\";\"GEO_OBJECT\";\"FREQ\";\"POPREF_MEASURE\";\"TIME_PERIOD\";\"OBS_VALUE\"\n"
            + "\"01081\";\"COM\";\"A\";\"PMUN\";2023;120\n"
            + "\"39274\";\"COM\";\"A\";\"PMUN\";2023;287\n";
        const string centroids =
            "\"code_commune_insee\",\"nom_de_la_commune\",\"code_postal\",\"latitude\",\"longitude\"\n"
            + "\"01081\",\"CHAMPFROMIER\",\"01410\",\"46.2\",\"5.8\"\n"
            + "\"39274\",\"LAJOUX\",\"01410\",\"46.3928253\",\"6.0066603\"\n";

        using var laPosteStream = Utf8Stream(laPoste, latin1: true);
        using var cogStream = Utf8Stream(cog);
        using var populationStream = Utf8Stream(population);
        using var centroidStream = Utf8Stream(centroids);
        var merged = FrenchCommuneReferenceParser.Merge(
            FrenchCommuneReferenceParser.ParseLaPoste(laPosteStream),
            FrenchCommuneReferenceParser.ParseCog(cogStream),
            FrenchCommuneReferenceParser.ParsePopulation(populationStream, 2023),
            FrenchCommuneReferenceParser.ParseCentroids(centroidStream));

        merged.Should().HaveCount(2);
        merged.Single(x => x.InseeCode == "39274").Should().BeEquivalentTo(
            new
            {
                Name = "Lajoux",
                RegionCode = "27",
                DepartmentCode = "39",
                PostalCodes = new[] { "01410", "39310" },
                Population = 287L,
                PopulationYear = 2023,
                Latitude = 46.3928253m,
                Longitude = 6.0066603m
            });
    }

    [Fact]
    public void ParseCog_PreservesLeadingZeroAndCorsicanCodes()
    {
        const string cog =
            "\"TYPECOM\",\"COM\",\"REG\",\"DEP\",\"CTCD\",\"ARR\",\"TNCC\",\"NCC\",\"NCCENR\","
            + "\"LIBELLE\",\"CAN\",\"COMPARENT\"\n"
            + "\"COM\",\"01001\",\"84\",\"01\",\"01D\",\"012\",\"5\",\"ABERGEMENT CLEMENCIAT\","
            + "\"Abergement-Clémenciat\",\"L'Abergement-Clémenciat\",\"0108\",\"\"\n"
            + "\"COM\",\"2A004\",\"94\",\"2A\",\"2AD\",\"2A2\",\"3\",\"AJACCIO\","
            + "\"Ajaccio\",\"Ajaccio\",\"2A04\",\"\"\n";
        using var stream = Utf8Stream(cog);

        var records = FrenchCommuneReferenceParser.ParseCog(stream);

        records.Keys.Should().BeEquivalentTo("01001", "2A004");
    }

    private static MemoryStream Utf8Stream(string value, bool latin1 = false)
    {
        var encoding = latin1 ? Encoding.Latin1 : new UTF8Encoding(false);
        return new MemoryStream(encoding.GetBytes(value));
    }
}
