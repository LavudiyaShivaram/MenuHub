using MenuHub.Domain.Common;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Domain.Menus;

public sealed class MenuItem : AuditableEntity
{
    public Guid RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public FoodType FoodType { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? ImagePath { get; set; }
    public int SortOrder { get; set; }
}
