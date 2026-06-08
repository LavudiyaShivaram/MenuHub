using Microsoft.Extensions.DependencyInjection;
using MenuHub.Application.Common.Interfaces;
using MenuHub.Infrastructure.Files;
using MenuHub.Infrastructure.Qr;

namespace MenuHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddSingleton<IQrCodeService, QrCodeService>();
        return services;
    }
}
