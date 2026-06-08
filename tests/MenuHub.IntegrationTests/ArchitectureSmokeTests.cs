using Microsoft.EntityFrameworkCore;
using MenuHub.Persistence;

namespace MenuHub.IntegrationTests;

public sealed class ArchitectureSmokeTests
{
    [Fact]
    public void MenuHubDbContext_CanBuildInMemoryOptions()
    {
        var options = new DbContextOptionsBuilder<MenuHubDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new MenuHubDbContext(options);
        Assert.NotNull(context.Model.FindEntityType("MenuHub.Domain.Restaurants.Restaurant"));
    }
}
