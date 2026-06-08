using Microsoft.AspNetCore.Identity;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Domain.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedDate { get; set; }
    public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
}
