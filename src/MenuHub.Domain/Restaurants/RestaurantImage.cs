using MenuHub.Domain.Common;

namespace MenuHub.Domain.Restaurants;

public sealed class RestaurantImage : AuditableEntity
{
    public Guid RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public RestaurantImageType ImageType { get; set; }
    public int SortOrder { get; set; }
}
