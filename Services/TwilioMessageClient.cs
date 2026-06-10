using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AtendenteWhatssApp.Services;

public sealed class TwilioMessageClient
{
    private readonly HttpClient _httpClient;

    public TwilioMessageClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TwilioMessageSendResult> SendWhatsappMessageAsync(
        string from,
        string to,
        string body,
        TwilioCredentials credentials,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(credentials.AccountSid) || string.IsNullOrWhiteSpace(credentials.AuthToken))
        {
            throw new InvalidOperationException("Twilio credentials are not configured.");
        }

        var accountSid = credentials.AccountSid.Trim();
        var authToken = credentials.AuthToken.Trim();
        var endpoint = $"2010-04-01/Accounts/{Uri.EscapeDataString(accountSid)}/Messages.json";
        var normalizedTo = PhoneNumberNormalizer.ToWhatsappAddress(to);
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["From"] = from,
                ["To"] = normalizedTo,
                ["Body"] = body
            })
        };

        var basicCredentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{accountSid}:{authToken}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basicCredentials);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new ExternalApiException((int)response.StatusCode, responseBody);
        }

        try
        {
            var payload = JsonSerializer.Deserialize<TwilioMessageResponse>(
                responseBody,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));

            return new TwilioMessageSendResult(payload?.Sid, payload?.Status);
        }
        catch (JsonException)
        {
            return new TwilioMessageSendResult(Sid: null, Status: null);
        }
    }

    private sealed record TwilioMessageResponse(string? Sid, string? Status);
}

public sealed record TwilioCredentials(string AccountSid, string AuthToken);

public sealed record TwilioMessageSendResult(string? Sid, string? Status);
