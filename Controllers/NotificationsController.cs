using Microsoft.AspNetCore.Mvc;
using Yaj.CustomerNotificationsService.DTOs;
using Yaj.CustomerNotificationsService.Models;
using Yaj.CustomerNotificationsService.Services;

namespace Yaj.CustomerNotificationsService.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationRepository _repository;
    private readonly INotificationProvider _notificationProvider;
    private readonly IWebhookDispatcher _webhookDispatcher;

    public NotificationsController(
        INotificationRepository repository,
        INotificationProvider notificationProvider,
        IWebhookDispatcher webhookDispatcher)
    {
        _repository = repository;
        _notificationProvider = notificationProvider;
        _webhookDispatcher = webhookDispatcher;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<ShipmentNotification>> GetAll()
    {
        return Ok(_repository.GetNotifications());
    }

    [HttpGet("kpis")]
    public ActionResult<KpiResponse> GetKpis()
    {
        var notifications = _repository.GetNotifications();
        var total = notifications.Count;
        var sent = notifications.Count(n => n.Status == NotificationStatus.Sent);
        var webhooksTriggered = _repository.GetWebhooks().Sum(w => w.TriggerCount);

        return Ok(new KpiResponse
        {
            NotificationsSent = sent,
            DeliveryRate = total == 0 ? 0 : Math.Round((double)sent / total * 100, 1),
            WebhooksTriggered = webhooksTriggered
        });
    }

    [HttpPost]
    public async Task<ActionResult<ShipmentNotification>> Create(CreateNotificationRequest request)
    {
        var notification = new ShipmentNotification
        {
            TrackingNumber = request.TrackingNumber.Trim(),
            CustomerName = request.CustomerName.Trim(),
            EventType = request.EventType.Trim(),
            Channel = request.Channel,
            Recipient = request.Recipient.Trim(),
            Message = BuildMessage(request.TrackingNumber, request.CustomerName, request.EventType),
            Status = NotificationStatus.Pending
        };

        _repository.AddNotification(notification);

        var sentSuccessfully = await _notificationProvider.SendAsync(notification);
        notification.Status = sentSuccessfully ? NotificationStatus.Sent : NotificationStatus.Failed;
        notification.SentAt = sentSuccessfully ? DateTime.UtcNow : null;
        notification.ErrorMessage = sentSuccessfully ? null : "Recipient was missing or invalid.";
        _repository.UpdateNotification(notification);

        await _webhookDispatcher.DispatchShipmentUpdateAsync(notification);

        return CreatedAtAction(nameof(GetAll), new { id = notification.Id }, notification);
    }

    private static string BuildMessage(string trackingNumber, string customerName, string eventType)
    {
        return eventType.ToLower() switch
        {
            "order confirmed" => $"Hi {customerName}, your shipment {trackingNumber} has been confirmed.",
            "dispatched" => $"Hi {customerName}, your shipment {trackingNumber} has been dispatched.",
            "out for delivery" => $"Hi {customerName}, your shipment {trackingNumber} is out for delivery today.",
            "delivered" => $"Hi {customerName}, your shipment {trackingNumber} has been delivered. Thank you for using LogiTrack Enterprise.",
            "delayed" => $"Hi {customerName}, your shipment {trackingNumber} has been delayed. We will keep you updated.",
            _ => $"Hi {customerName}, your shipment {trackingNumber} status changed to: {eventType}."
        };
    }
}
