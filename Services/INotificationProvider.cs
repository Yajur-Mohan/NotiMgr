using Yaj.CustomerNotificationsService.Models;

namespace Yaj.CustomerNotificationsService.Services;

public interface INotificationProvider
{
    Task<bool> SendAsync(ShipmentNotification notification);
}
