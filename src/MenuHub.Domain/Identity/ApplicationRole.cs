using Microsoft.AspNetCore.Identity;

namespace MenuHub.Domain.Identity;

public sealed class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
}
