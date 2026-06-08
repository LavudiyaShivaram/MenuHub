using MenuHub.Application.Common.Interfaces;
using MenuHub.Domain.Auditing;
using MenuHub.Domain.Menus;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Persistence.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly MenuHubDbContext _dbContext;

    public UnitOfWork(MenuHubDbContext dbContext)
    {
        _dbContext = dbContext;
        Restaurants = new Repository<Restaurant>(dbContext);
        RestaurantImages = new Repository<RestaurantImage>(dbContext);
        Categories = new Repository<Category>(dbContext);
        MenuItems = new Repository<MenuItem>(dbContext);
        RestaurantQrs = new Repository<RestaurantQr>(dbContext);
        RestaurantViews = new Repository<RestaurantView>(dbContext);
        AuditLogs = new Repository<AuditLog>(dbContext);
    }

    public IRepository<Restaurant> Restaurants { get; }
    public IRepository<RestaurantImage> RestaurantImages { get; }
    public IRepository<Category> Categories { get; }
    public IRepository<MenuItem> MenuItems { get; }
    public IRepository<RestaurantQr> RestaurantQrs { get; }
    public IRepository<RestaurantView> RestaurantViews { get; }
    public IRepository<AuditLog> AuditLogs { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SaveChangesAsync(cancellationToken);
}
