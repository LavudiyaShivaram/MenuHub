using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Persistence.Configurations;

public sealed class RestaurantImageConfiguration : IEntityTypeConfiguration<RestaurantImage>
{
    public void Configure(EntityTypeBuilder<RestaurantImage> builder)
    {
        builder.ToTable("RestaurantImages");
        builder.HasKey(x => x.Id);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.Property(x => x.FilePath).HasMaxLength(500).IsRequired();
        builder.Property(x => x.AltText).HasMaxLength(250);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.Images).HasForeignKey(x => x.RestaurantId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class RestaurantQrConfiguration : IEntityTypeConfiguration<RestaurantQr>
{
    public void Configure(EntityTypeBuilder<RestaurantQr> builder)
    {
        builder.ToTable("RestaurantQR");
        builder.HasKey(x => x.Id);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.Property(x => x.PublicMenuUrl).HasMaxLength(500).IsRequired();
        builder.Property(x => x.QrImagePath).HasMaxLength(500).IsRequired();
        builder.HasIndex(x => x.RestaurantId).IsUnique().HasDatabaseName("UX_RestaurantQR_RestaurantId");
        builder.HasOne(x => x.Restaurant).WithOne(x => x.RestaurantQr).HasForeignKey<RestaurantQr>(x => x.RestaurantId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class RestaurantViewConfiguration : IEntityTypeConfiguration<RestaurantView>
{
    public void Configure(EntityTypeBuilder<RestaurantView> builder)
    {
        builder.ToTable("RestaurantViews");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IpAddressHash).HasMaxLength(128);
        builder.Property(x => x.UserAgent).HasMaxLength(500);
        builder.Property(x => x.Referrer).HasMaxLength(500);
        builder.HasIndex(x => new { x.RestaurantId, x.ViewedDate }).HasDatabaseName("IX_RestaurantViews_Restaurant_Date");
        builder.HasOne(x => x.Restaurant).WithMany(x => x.Views).HasForeignKey(x => x.RestaurantId).OnDelete(DeleteBehavior.Cascade);
    }
}
