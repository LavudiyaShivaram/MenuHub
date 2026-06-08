using MenuHub.Domain.Common;
using MenuHub.Domain.Identity;
using MenuHub.Domain.Menus;

namespace MenuHub.Domain.Restaurants;

public sealed class Restaurant : AuditableEntity
{
    public Guid OwnerUserId { get; set; }
    public ApplicationUser? Owner { get; set; }

    public string RestaurantName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? CoverImageUrl { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = "India";
    public string PostalCode { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Website { get; set; }
    public TimeSpan? OpeningTime { get; set; }
    public TimeSpan? ClosingTime { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
    public bool IsPublished { get; set; }

    public ICollection<RestaurantImage> Images { get; set; } = new List<RestaurantImage>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    public RestaurantQr? RestaurantQr { get; set; }
    public ICollection<RestaurantView> Views { get; set; } = new List<RestaurantView>();
}
