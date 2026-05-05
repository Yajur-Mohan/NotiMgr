using Yaj.CustomerNotificationsService.Models;

namespace Yaj.CustomerNotificationsService.Services;

/// <summary>
/// Simulates SMS/email delivery. This avoids needing paid SMS or email API keys for the project demo.
/// </summary>
public class ConsoleNotificationProvider : INotificationProvider
{
    public Task<bool> SendAsync(ShipmentNotification notification)
    {
        Console.WriteLine("---- CUSTOMER NOTIFICATION ----");
        Console.WriteLine($"Channel: {notification.Channel}");
        Console.WriteLine($"To: {notification.Recipient}");
        Console.WriteLine($"Message: {notification.Message}");
        Console.WriteLine("--------------------------------");

        // For demo purposes, a missing recipient fails; otherwise it succeeds.
        var successful = !string.IsNullOrWhiteSpace(notification.Recipient);
        return Task.FromResult(successful);
    }
}
