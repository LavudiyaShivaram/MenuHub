using MenuHub.Domain.Common;

namespace MenuHub.Domain.Restaurants;

public sealed class RestaurantQr : AuditableEntity
{
    public Guid RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }
    public string PublicMenuUrl { get; set; } = string.Empty;
    public string QrImagePath { get; set; } = string.Empty;
    public int DownloadCount { get; set; }
    public DateTimeOffset GeneratedDate { get; set; } = DateTimeOffset.UtcNow;
}
