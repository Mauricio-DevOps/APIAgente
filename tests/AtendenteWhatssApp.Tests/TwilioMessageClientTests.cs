using System.Net;
using System.Net.Http.Headers;
using System.Text;
using AtendenteWhatssApp.Services;

namespace AtendenteWhatssApp.Tests;

public sealed class TwilioMessageClientTests
{
    [Fact]
    public async Task SendWhatsappMessageAsyncUsesProvidedCredentials()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent("""{"sid":"SM123","status":"queued"}""", Encoding.UTF8, "application/json")
        };
        var handler = new CapturingHandler(response);
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.twilio.com/")
        };
        var client = new TwilioMessageClient(httpClient);

        var result = await client.SendWhatsappMessageAsync(
            from: "whatsapp:+551138722311",
            to: "+553194981708",
            body: "Oi",
            credentials: new TwilioCredentials("AC_store_account", "store_auth_token"),
            cancellationToken: CancellationToken.None);

        Assert.Equal(new Uri("https://api.twilio.com/2010-04-01/Accounts/AC_store_account/Messages.json"), handler.RequestUri);
        Assert.Equal("Basic", handler.Authorization?.Scheme);
        Assert.Equal(
            Convert.ToBase64String(Encoding.ASCII.GetBytes("AC_store_account:store_auth_token")),
            handler.Authorization?.Parameter);
        Assert.Contains("From=whatsapp%3A%2B551138722311", handler.RequestBody);
        Assert.Contains("To=whatsapp%3A%2B553194981708", handler.RequestBody);
        Assert.Equal("SM123", result.Sid);
        Assert.Equal("queued", result.Status);
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;

        public CapturingHandler(HttpResponseMessage response)
        {
            _response = response;
        }

        public Uri? RequestUri { get; private set; }

        public AuthenticationHeaderValue? Authorization { get; private set; }

        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            Authorization = request.Headers.Authorization;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return _response;
        }
    }
}
