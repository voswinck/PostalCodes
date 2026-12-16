using System.Net;
using FluentAssertions;
using PostalCodes.Core;

namespace PostalCodes.Tests;

public sealed class PostalCodesNetClientTests
{
    [Fact]
    public async Task ReportsNotFoundWithoutCreatingAnEnrichment()
    {
        var cache = Path.Combine(Path.GetTempPath(), "PostalCodesNetTests-" + Guid.NewGuid());
        try
        {
            using var http = new HttpClient(new StubHandler(new HttpResponseMessage(HttpStatusCode.NotFound)));

            var result = await new PostalCodesNetClient(http)
                .FindAsync("germany", "01054", cache, false, CancellationToken.None);

            result.Status.Should().Be("not-found");
            result.Place.Should().BeNull();
        }
        finally
        {
            if (Directory.Exists(cache))
            {
                Directory.Delete(cache);
            }
        }
    }

    [Fact]
    public async Task RetriesTemporaryFailuresAndReusesValidatedCache()
    {
        var cache = Path.Combine(Path.GetTempPath(), "PostalCodesNetTests-" + Guid.NewGuid());
        var handler = new StubHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    <link rel="canonical" href="https://postal-codes.net/codes/germany/01054/">
                    <h1>01054 Postcode</h1><dl class="stats">
                    <div class="stat"><dt>Municipality</dt><dd>Dresden</dd></div>
                    <div class="stat"><dt>Residents</dt><dd>13,172</dd></div></dl>
                    """)
            });
        try
        {
            using var http = new HttpClient(handler);
            var client = new PostalCodesNetClient(http);

            var first = await client.FindAsync("germany", "01054", cache, false, CancellationToken.None);
            var cached = await client.FindAsync("germany", "01054", cache, false, CancellationToken.None);

            first.Place!.Municipality.Should().Be("Dresden");
            cached.Should().BeEquivalentTo(first);
            handler.Requests.Should().Be(2);
            Directory.GetFiles(cache, "*.tmp").Should().BeEmpty();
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
