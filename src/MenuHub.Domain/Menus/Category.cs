using MenuHub.Domain.Common;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Domain.Menus;

public sealed class Category : AuditableEntity
{
    public Guid RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
