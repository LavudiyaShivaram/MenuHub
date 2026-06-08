using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Persistence.Configurations;

public sealed class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("Restaurants");
        builder.HasKey(x => x.Id);
        builder.HasQueryFilter(x => !x.IsDeleted);
        
        builder.Property(x => x.RestaurantName).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.LogoUrl).HasMaxLength(500);
        builder.Property(x => x.CoverImageUrl).HasMaxLength(500);
        builder.Property(x => x.Address).HasMaxLength(250).IsRequired();
        builder.Property(x => x.City).HasMaxLength(120).IsRequired();
        builder.Property(x => x.State).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Country).HasMaxLength(120).IsRequired();
        builder.Property(x => x.PostalCode).HasMaxLength(20).IsRequired();
        builder.Property(x => x.PhoneNumber).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Website).HasMaxLength(500);
        builder.Property(x => x.OpeningTime);
        builder.Property(x => x.ClosingTime);
        builder.Property(x => x.FacebookUrl).HasMaxLength(500);
        builder.Property(x => x.InstagramUrl).HasMaxLength(500);
        builder.Property(x => x.TwitterUrl).HasMaxLength(500);
        builder.Property(x => x.SeoTitle).HasMaxLength(160);
        builder.Property(x => x.SeoDescription).HasMaxLength(160);
        
        builder.HasIndex(x => x.Slug).IsUnique().HasDatabaseName("UX_Restaurants_Slug");
        builder.HasIndex(x => x.OwnerUserId).HasDatabaseName("IX_Restaurants_OwnerUserId");
        builder.HasOne(x => x.Owner).WithMany(x => x.Restaurants).HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
