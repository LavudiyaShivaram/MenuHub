using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using MenuHub.Application.Auth;
using MenuHub.Application.Restaurants;

namespace MenuHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddAutoMapper(typeof(RestaurantMappingProfile).Assembly);

        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<ForgotPasswordRequest>, ForgotPasswordRequestValidator>();
        services.AddScoped<IValidator<ResetPasswordRequest>, ResetPasswordRequestValidator>();
        services.AddScoped<IValidator<ConfirmEmailRequest>, ConfirmEmailRequestValidator>();

        services.AddScoped<IValidator<CreateRestaurantRequest>, CreateRestaurantRequestValidator>();
        services.AddScoped<IValidator<UpdateRestaurantRequest>, UpdateRestaurantRequestValidator>();

        return services;
    }
}
