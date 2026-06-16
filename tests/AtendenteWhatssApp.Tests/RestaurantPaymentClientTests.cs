using System.Net;
using System.Text;
using System.Text.Json;
using AtendenteWhatssApp.Models;
using AtendenteWhatssApp.Options;
using AtendenteWhatssApp.Services;
using Microsoft.Extensions.Options;

namespace AtendenteWhatssApp.Tests;

public sealed class RestaurantPaymentClientTests
{
    [Fact]
    public async Task SaveMercadoPagoSettingsAsyncSendsInternalRequestAndReturnsSafeStatus()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """
                {
                  "storeId": "whatsapp:+5511999999999",
                  "isEnabled": true,
                  "hasAccessToken": true,
                  "hasWebhookSecret": true,
                  "mercadoPagoUserId": "seller-1",
                  "updatedAtUtc": "2026-06-16T12:00:00.0000000Z"
                }
                """,
                Encoding.UTF8,
                "application/json")
        };
        var handler = new CapturingHandler(response);
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://restaurant.example")
        };
        var client = new RestaurantPaymentClient(
            httpClient,
            Microsoft.Extensions.Options.Options.Create(new InternalApiOptions { ServiceKey = "service-key" }));

        var result = await client.SaveMercadoPagoSettingsAsync(
            new AgentMercadoPagoSettingsUpsertRequest(
                "whatsapp:+5511999999999",
                "APP_USR-token",
                "webhook-secret"),
            CancellationToken.None);

        Assert.Equal(HttpMethod.Put, handler.Method);
        Assert.Equal(
            new Uri("https://restaurant.example/api/internal/payment-settings/mercadopago"),
            handler.RequestUri);
        Assert.Equal("service-key", handler.ServiceKey);
        using var requestJson = JsonDocument.Parse(handler.RequestBody ?? "{}");
        Assert.Equal("whatsapp:+5511999999999", requestJson.RootElement.GetProperty("storeId").GetString());
        Assert.Equal("APP_USR-token", requestJson.RootElement.GetProperty("accessToken").GetString());
        Assert.Equal("webhook-secret", requestJson.RootElement.GetProperty("webhookSecret").GetString());
        Assert.Equal("seller-1", result.MercadoPagoUserId);
        Assert.True(result.HasAccessToken);
        Assert.True(result.HasWebhookSecret);
        Assert.DoesNotContain("APP_USR-token", result.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("webhook-secret", result.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetMercadoPagoSettingsAsyncUsesStoreIdQueryAndInternalHeader()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """
                {
                  "storeId": "whatsapp:+5511999999999",
                  "isEnabled": false,
                  "hasAccessToken": false,
                  "hasWebhookSecret": false,
                  "mercadoPagoUserId": null,
                  "updatedAtUtc": ""
                }
                """,
                Encoding.UTF8,
                "application/json")
        };
        var handler = new CapturingHandler(response);
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://restaurant.example")
        };
        var client = new RestaurantPaymentClient(
            httpClient,
            Microsoft.Extensions.Options.Options.Create(new InternalApiOptions { ServiceKey = "service-key" }));

        var result = await client.GetMercadoPagoSettingsAsync(
            "whatsapp:+5511999999999",
            CancellationToken.None);

        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.Equal(
            new Uri("https://restaurant.example/api/internal/payment-settings/mercadopago?storeId=whatsapp%3A%2B5511999999999"),
            handler.RequestUri);
        Assert.Equal("service-key", handler.ServiceKey);
        Assert.False(result.IsEnabled);
        Assert.False(result.HasAccessToken);
        Assert.False(result.HasWebhookSecret);
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;

        public CapturingHandler(HttpResponseMessage response)
        {
            _response = response;
        }

        public HttpMethod? Method { get; private set; }

        public Uri? RequestUri { get; private set; }

        public string? ServiceKey { get; private set; }

        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Method = request.Method;
            RequestUri = request.RequestUri;
            ServiceKey = request.Headers.TryGetValues("X-Internal-Service-Key", out var values)
                ? values.SingleOrDefault()
                : null;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return _response;
        }
    }
}
