using Yaj.CustomerNotificationsService.Models;

namespace Yaj.CustomerNotificationsService.Services;

public interface IWebhookDispatcher
{
    Task DispatchShipmentUpdateAsync(ShipmentNotification notification);
}
