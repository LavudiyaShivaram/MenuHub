using MenuHub.Domain.Identity;
using MenuHub.Domain.Restaurants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MenuHub.Persistence.Seeding;

public static class RestaurantSeeding
{
    public static async Task SeedRestaurantsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MenuHubDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await dbContext.Restaurants.AnyAsync())
        {
            return;
        }

        var ownerEmail = "owner@restaurant.com";
        var ownerUser = await userManager.FindByEmailAsync(ownerEmail);

        if (ownerUser is null)
        {
            ownerUser = new ApplicationUser
            {
                Email = ownerEmail,
                UserName = ownerEmail,
                FullName = "Restaurant Owner",
                IsActive = true,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(ownerUser, "SecurePass@123");
            await userManager.AddToRoleAsync(ownerUser, Roles.RestaurantOwner);
        }

        var restaurants = new List<Restaurant>
        {
            new()
            {
                OwnerUserId = ownerUser.Id,
                RestaurantName = "Paradise Biryani",
                Slug = "paradise-biryani",
                Description = "Authentic Hyderabadi biryani and traditional Mughal cuisine",
                Address = "123 Old City Road",
                City = "Hyderabad",
                State = "Telangana",
                Country = "India",
                PostalCode = "500002",
                PhoneNumber = "+91-40-2323-1234",
                Email = "info@paradisebiryani.com",
                Website = "https://www.paradisebiryani.com",
                LogoUrl = "https://via.placeholder.com/150?text=Paradise+Biryani",
                CoverImageUrl = "https://via.placeholder.com/800x300?text=Paradise+Biryani",
                OpeningTime = new TimeSpan(11, 0, 0),
                ClosingTime = new TimeSpan(23, 0, 0),
                FacebookUrl = "https://facebook.com/paradisebiryani",
                InstagramUrl = "https://instagram.com/paradisebiryani",
                TwitterUrl = "https://twitter.com/paradisebiryani",
                SeoTitle = "Paradise Biryani - Authentic Hyderabadi Biryani",
                SeoDescription = "Experience authentic Hyderabadi biryani at Paradise Biryani",
                IsPublished = true
            },
            new()
            {
                OwnerUserId = ownerUser.Id,
                RestaurantName = "Mehfil Restaurant",
                Slug = "mehfil-restaurant",
                Description = "North Indian, Mughal, and Continental cuisine",
                Address = "456 Park Avenue",
                City = "Mumbai",
                State = "Maharashtra",
                Country = "India",
                PostalCode = "400020",
                PhoneNumber = "+91-22-6789-0123",
                Email = "contact@mehfil.com",
                Website = "https://www.mehfil-restaurant.com",
                LogoUrl = "https://via.placeholder.com/150?text=Mehfil",
                CoverImageUrl = "https://via.placeholder.com/800x300?text=Mehfil+Restaurant",
                OpeningTime = new TimeSpan(12, 0, 0),
                ClosingTime = new TimeSpan(23, 30, 0),
                FacebookUrl = "https://facebook.com/mehfil",
                InstagramUrl = "https://instagram.com/mehfil",
                TwitterUrl = "https://twitter.com/mehfil",
                SeoTitle = "Mehfil Restaurant - North Indian Mughal Cuisine",
                SeoDescription = "Enjoy fine dining North Indian and Mughal cuisine at Mehfil",
                IsPublished = true
            },
            new()
            {
                OwnerUserId = ownerUser.Id,
                RestaurantName = "Pista House",
                Slug = "pista-house",
                Description = "Traditional haleem, biryani, and Andhra cuisine specialist",
                Address = "789 Nampally Street",
                City = "Hyderabad",
                State = "Telangana",
                Country = "India",
                PostalCode = "500001",
                PhoneNumber = "+91-40-2333-5555",
                Email = "hello@pistahouse.com",
                Website = "https://www.pistahouse.com",
                LogoUrl = "https://via.placeholder.com/150?text=Pista+House",
                CoverImageUrl = "https://via.placeholder.com/800x300?text=Pista+House",
                OpeningTime = new TimeSpan(10, 0, 0),
                ClosingTime = new TimeSpan(22, 0, 0),
                FacebookUrl = "https://facebook.com/pistahouse",
                InstagramUrl = "https://instagram.com/pistahouse",
                TwitterUrl = "https://twitter.com/pistahouse",
                SeoTitle = "Pista House - Premium Haleem and Biryani",
                SeoDescription = "Famous for traditional haleem and authentic Hyderabadi biryani",
                IsPublished = true
            }
        };

        await dbContext.Restaurants.AddRangeAsync(restaurants);
        await dbContext.SaveChangesAsync();
    }
}
