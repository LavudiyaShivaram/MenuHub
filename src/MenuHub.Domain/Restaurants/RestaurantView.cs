using MenuHub.Domain.Common;

namespace MenuHub.Domain.Restaurants;

public sealed class RestaurantView : Entity
{
    public Guid RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }
    public DateTimeOffset ViewedDate { get; set; } = DateTimeOffset.UtcNow;
    public string? IpAddressHash { get; set; }
    public string? UserAgent { get; set; }
    public string? Referrer { get; set; }
}
