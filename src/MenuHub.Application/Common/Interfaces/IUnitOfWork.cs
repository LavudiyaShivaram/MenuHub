using MenuHub.Domain.Auditing;
using MenuHub.Domain.Menus;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IRepository<Restaurant> Restaurants { get; }
    IRepository<RestaurantImage> RestaurantImages { get; }
    IRepository<Category> Categories { get; }
    IRepository<MenuItem> MenuItems { get; }
    IRepository<RestaurantQr> RestaurantQrs { get; }
    IRepository<RestaurantView> RestaurantViews { get; }
    IRepository<AuditLog> AuditLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
