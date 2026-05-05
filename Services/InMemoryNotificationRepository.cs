using Yaj.CustomerNotificationsService.Models;

namespace Yaj.CustomerNotificationsService.Services;

/// <summary>
/// Simple in-memory repository for demo/ICE task purposes.
/// Replace this class with an EF Core repository when a real database is added.
/// </summary>
public class InMemoryNotificationRepository : INotificationRepository
{
    private readonly List<ShipmentNotification> _notifications = new();
    private readonly List<WebhookSubscription> _webhooks = new();
    private readonly object _lock = new();

    public InMemoryNotificationRepository()
    {
        // Seed data so the dashboard has information when the app starts.
        _notifications.AddRange(new[]
        {
            new ShipmentNotification
            {
                TrackingNumber = "LOG-9824-01",
                CustomerName = "Aiden Naidoo",
                EventType = "Out for Delivery",
                Channel = NotificationChannel.Sms,
                Recipient = "+27821234567",
                Message = "Your parcel LOG-9824-01 is out for delivery.",
                Status = NotificationStatus.Sent,
                SentAt = DateTime.UtcNow.AddMinutes(-20)
            },
            new ShipmentNotification
            {
                TrackingNumber = "LOG-8721-04",
                CustomerName = "Sarah Lee",
                EventType = "Order Confirmed",
                Channel = NotificationChannel.Email,
                Recipient = "sarah@example.com",
                Message = "Your shipment LOG-8721-04 has been confirmed.",
                Status = NotificationStatus.Sent,
                SentAt = DateTime.UtcNow.AddMinutes(-40)
            },
            new ShipmentNotification
            {
                TrackingNumber = "LOG-5561-88",
                CustomerName = "Mike Chen",
                EventType = "Status Update",
                Channel = NotificationChannel.Sms,
                Recipient = "+27829876543",
                Message = "Your shipment LOG-5561-88 status has been updated.",
                Status = NotificationStatus.Pending
            }
        });

        _webhooks.Add(new WebhookSubscription
        {
            ClientName = "Demo Enterprise Client",
            EndpointUrl = "https://webhook.site/demo-endpoint",
            Secret = "demo-secret",
            TriggerCount = 43
        });
    }

    public IReadOnlyList<ShipmentNotification> GetNotifications()
    {
        lock (_lock)
        {
            return _notifications
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }
    }

    public ShipmentNotification? GetNotification(Guid id)
    {
        lock (_lock)
        {
            return _notifications.FirstOrDefault(n => n.Id == id);
        }
    }

    public void AddNotification(ShipmentNotification notification)
    {
        lock (_lock)
        {
            _notifications.Add(notification);
        }
    }

    public void UpdateNotification(ShipmentNotification notification)
    {
        lock (_lock)
        {
            var index = _notifications.FindIndex(n => n.Id == notification.Id);
            if (index >= 0)
            {
                _notifications[index] = notification;
            }
        }
    }

    public IReadOnlyList<WebhookSubscription> GetWebhooks()
    {
        lock (_lock)
        {
            return _webhooks
                .OrderByDescending(w => w.CreatedAt)
                .ToList();
        }
    }

    public WebhookSubscription? GetWebhook(Guid id)
    {
        lock (_lock)
        {
            return _webhooks.FirstOrDefault(w => w.Id == id);
        }
    }

    public void AddWebhook(WebhookSubscription subscription)
    {
        lock (_lock)
        {
            _webhooks.Add(subscription);
        }
    }

    public void DisableWebhook(Guid id)
    {
        lock (_lock)
        {
            var webhook = _webhooks.FirstOrDefault(w => w.Id == id);
            if (webhook is not null)
            {
                webhook.IsActive = false;
            }
        }
    }

    public void RecordWebhookAttempt(Guid webhookId, bool successful)
    {
        lock (_lock)
        {
            var webhook = _webhooks.FirstOrDefault(w => w.Id == webhookId);
            if (webhook is null) return;

            webhook.TriggerCount++;
            if (!successful)
            {
                webhook.FailedCount++;
            }
        }
    }
}
