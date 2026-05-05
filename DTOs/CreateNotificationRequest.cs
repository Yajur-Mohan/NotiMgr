using System.ComponentModel.DataAnnotations;
using Yaj.CustomerNotificationsService.Models;

namespace Yaj.CustomerNotificationsService.DTOs;

/// <summary>
/// Request body used when a shipment status changes and the system must notify the customer.
/// </summary>
public class CreateNotificationRequest
{
    [Required]
    public string TrackingNumber { get; set; } = string.Empty;

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    public string EventType { get; set; } = string.Empty;

    [Required]
    public NotificationChannel Channel { get; set; }

    [Required]
    public string Recipient { get; set; } = string.Empty;
}
