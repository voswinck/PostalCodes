using System.Net;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class PlzPostleitzahlClientTests
{
    [Theory]
    [InlineData("1264")]
    [InlineData("0126A")]
    [InlineData("01264&bundesland=Other")]
    public void RejectsNonGermanPostcodeInput(string postcode)
    {
        var action = () => PlzPostleitzahlClient.GetUrl(postcode);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public async Task RetriesTemporaryFailuresAndCachesMatchingOrt()
    {
        var cache = Path.Combine(Path.GetTempPath(), "PlzPostleitzahlTests-" + Guid.NewGuid());
        var handler = new StubHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    <div class="row-fluid"><div class="span3">PLZ:</div><div class="span6">01264</div></div>
                    <div class="row-fluid"><div class="span3">Ort:</div><div class="span3">Dresden</div></div>
                    """)
            });
        try
        {
            using var http = new HttpClient(handler);
            var client = new PlzPostleitzahlClient(http);
            var first = await client.FindAsync("01264", cache, false, CancellationToken.None);
            var cached = await client.FindAsync("01264", cache, false, CancellationToken.None);

            first.City.Should().Be("Dresden");
            first.Status.Should().Be("matched");
            first.SourceUrl.Query.Should().Be("?parm=01264");
            cached.Should().BeEquivalentTo(first);
            handler.Requests.Should().Be(2);
        }
        finally
        {
            if (Directory.Exists(cache))
            {
                foreach (var file in Directory.GetFiles(cache))
                {
                    File.Delete(file);
                }
                Directory.Delete(cache);
            }
        }
    }

    [Fact]
    public async Task RecordsConflictingOrtValuesAsAmbiguous()
    {
        var cache = Path.Combine(Path.GetTempPath(), "PlzPostleitzahlTests-" + Guid.NewGuid());
        var handler = new StubHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    <div class="row-fluid"><div class="span3">PLZ:</div><div class="span6">01454</div></div>
                    <div class="row-fluid"><div class="span3">Ort:</div><div class="span3">Place A</div></div>
                    <div class="row-fluid"><div class="span3">Ort:</div><div class="span3">Place B</div></div>
                    """)
            });
        try
        {
            using var http = new HttpClient(handler);
            var lookup = await new PlzPostleitzahlClient(http).FindAsync(
                "01454", cache, false, CancellationToken.None);

            lookup.City.Should().BeNull();
            lookup.Status.Should().Be("ambiguous");
        }
        finally
        {
            if (Directory.Exists(cache))
            {
                foreach (var file in Directory.GetFiles(cache))
                    File.Delete(file);
                Directory.Delete(cache);
            }
        }
    }

    private sealed class StubHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> queue = new(responses);
        public int Requests { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            return Task.FromResult(queue.Dequeue());
        }
    }
}
