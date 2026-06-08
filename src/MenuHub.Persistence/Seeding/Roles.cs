namespace MenuHub.Persistence.Seeding;

public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string RestaurantOwner = "RestaurantOwner";
    public const string Customer = "Customer";

    public static readonly string[] All = [SuperAdmin, RestaurantOwner, Customer];
}
