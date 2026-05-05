using System.Net.Http.Json;
using Yaj.CustomerNotificationsService.Models;

namespace Yaj.CustomerNotificationsService.Services;

/// <summary>
/// Sends shipment status updates to active enterprise client webhook endpoints.
/// </summary>
public class WebhookDispatcher : IWebhookDispatcher
{
    private readonly HttpClient _httpClient;
    private readonly INotificationRepository _repository;
    private readonly ILogger<WebhookDispatcher> _logger;

    public WebhookDispatcher(
        HttpClient httpClient,
        INotificationRepository repository,
        ILogger<WebhookDispatcher> logger)
    {
        _httpClient = httpClient;
        _repository = repository;
        _logger = logger;
    }

    public async Task DispatchShipmentUpdateAsync(ShipmentNotification notification)
    {
        var activeWebhooks = _repository.GetWebhooks().Where(w => w.IsActive).ToList();

        var payload = new
        {
            eventType = notification.EventType,
            trackingNumber = notification.TrackingNumber,
            customerName = notification.CustomerName,
            notificationStatus = notification.Status.ToString(),
            sentAt = notification.SentAt,
            message = notification.Message
        };

        foreach (var webhook in activeWebhooks)
        {
            var successful = false;

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, webhook.EndpointUrl)
                {
                    Content = JsonContent.Create(payload)
                };

                request.Headers.Add("X-LogiTrack-Event", notification.EventType);

                if (!string.IsNullOrWhiteSpace(webhook.Secret))
                {
                    request.Headers.Add("X-LogiTrack-Secret", webhook.Secret);
                }

                using var response = await _httpClient.SendAsync(request);
                successful = response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Webhook dispatch failed for {Endpoint}", webhook.EndpointUrl);
            }
            finally
            {
                _repository.RecordWebhookAttempt(webhook.Id, successful);
            }
        }
    }
}
