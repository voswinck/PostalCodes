using FluentAssertions;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class GeoBoundariesStateIngestionServiceTests
{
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
}
