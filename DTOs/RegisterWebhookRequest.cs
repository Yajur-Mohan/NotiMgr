using System.ComponentModel.DataAnnotations;

namespace Yaj.CustomerNotificationsService.DTOs;

/// <summary>
/// Request body used to register a client webhook endpoint.
/// </summary>
public class RegisterWebhookRequest
{
    [Required]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    [Url]
    public string EndpointUrl { get; set; } = string.Empty;

    public string? Secret { get; set; }
}
