using Microsoft.AspNetCore.Identity;
using MenuHub.Domain.Identity;
using MenuHub.Persistence.Seeding;

namespace MenuHub.Api.Services;

public static class IdentityRoleSeeder
{
    public static async Task SeedIdentityRolesAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        foreach (var roleName in Roles.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new ApplicationRole
            {
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant(),
                Description = $"{roleName} role"
            });

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Unable to seed role '{roleName}': {errors}");
            }
        }
    }
}
