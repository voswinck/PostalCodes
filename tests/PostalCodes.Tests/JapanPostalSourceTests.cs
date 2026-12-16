using System.Text;
using FluentAssertions;
using PostalCodes.Core;
using PostalCodes.SqlServer;

namespace PostalCodes.Tests;

public sealed class JapanPostalSourceTests
{
    [Fact]
    public void ParsesJapanPostCsv()
    {
        const string csv =
            "01101,\"060  \",\"0600000\",\"ホッカイドウ\",\"サッポロシチュウオウク\"," +
            "\"イカニケイサイガナイバアイ\",\"北海道\",\"札幌市中央区\"," +
            "\"以下に掲載がない場合\",0,0,0,0,0,0";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var row = JapanPostPostalParser.Parse(stream).Single();

        row.PostalCode.Should().Be("0600000");
        row.Prefecture.Should().Be("北海道");
        row.Municipality.Should().Be("札幌市中央区");
        JapanPostPostalParser.StateIso(row.MunicipalityCode).Should().Be("JP-01");
    }

    [Fact]
    public void MapsOfficialLocalityWithoutInventingCoordinates()
    {
        var row = new JapanPostPostalRecord(
            "13101", "1000001", "東京都", "千代田区", "千代田");

        var record = JapanPostAdapter.ToRecord(
            row, new Uri("https://example.test/japan-post.zip"), DateTimeOffset.UtcNow);

        record.City.Should().Be("千代田区");
        record.SuburbOrAddress.Should().Be("千代田");
        record.StateIso.Should().Be("JP-13");
        record.Latitude.Should().BeNull();
        record.Longitude.Should().BeNull();
    }
}
