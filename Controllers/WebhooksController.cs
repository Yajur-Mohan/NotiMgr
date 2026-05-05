using Microsoft.AspNetCore.Mvc;
using Yaj.CustomerNotificationsService.DTOs;
using Yaj.CustomerNotificationsService.Models;
using Yaj.CustomerNotificationsService.Services;

namespace Yaj.CustomerNotificationsService.Controllers;

[ApiController]
[Route("api/webhooks")]
public class WebhooksController : ControllerBase
{
    private readonly INotificationRepository _repository;
    private readonly IWebhookDispatcher _webhookDispatcher;

    public WebhooksController(
        INotificationRepository repository,
        IWebhookDispatcher webhookDispatcher)
    {
        _repository = repository;
        _webhookDispatcher = webhookDispatcher;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<WebhookSubscription>> GetAll()
    {
        return Ok(_repository.GetWebhooks());
    }

    [HttpPost]
    public ActionResult<WebhookSubscription> Register(RegisterWebhookRequest request)
    {
        var subscription = new WebhookSubscription
        {
            ClientName = request.ClientName.Trim(),
            EndpointUrl = request.EndpointUrl.Trim(),
            Secret = string.IsNullOrWhiteSpace(request.Secret) ? null : request.Secret.Trim(),
            IsActive = true
        };

        _repository.AddWebhook(subscription);
        return CreatedAtAction(nameof(GetAll), new { id = subscription.Id }, subscription);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Disable(Guid id)
    {
        var webhook = _repository.GetWebhook(id);
        if (webhook is null)
        {
            return NotFound("Webhook subscription not found.");
        }

        _repository.DisableWebhook(id);
        return NoContent();
    }

    [HttpPost("test")]
    public async Task<IActionResult> SendTestWebhook()
    {
        var demoNotification = new ShipmentNotification
        {
            TrackingNumber = "TEST-0001",
            CustomerName = "Demo Customer",
            EventType = "Webhook Test",
            Channel = NotificationChannel.Email,
            Recipient = "demo@example.com",
            Message = "This is a test webhook notification.",
            Status = NotificationStatus.Sent,
            SentAt = DateTime.UtcNow
        };

        await _webhookDispatcher.DispatchShipmentUpdateAsync(demoNotification);
        return Ok("Test webhook triggered.");
    }
}
