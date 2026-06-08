DECLARE @OwnerId uniqueidentifier = NEWID();
DECLARE @OwnerRoleId uniqueidentifier = NEWID();

INSERT INTO [Roles] ([Id], [Name], [NormalizedName], [Description])
VALUES
(NEWID(), 'SuperAdmin', 'SUPERADMIN', 'Platform administrator'),
(@OwnerRoleId, 'RestaurantOwner', 'RESTAURANTOWNER', 'Restaurant tenant owner'),
(NEWID(), 'Customer', 'CUSTOMER', 'Public customer');

INSERT INTO [Users] ([Id], [FullName], [IsActive], [CreatedDate], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled], [AccessFailedCount])
VALUES (@OwnerId, 'Sample Owner', 1, SYSUTCDATETIME(), 'owner@menuhub.local', 'OWNER@MENUHUB.LOCAL', 'owner@menuhub.local', 'OWNER@MENUHUB.LOCAL', 1, 0, 0, 1, 0);

INSERT INTO [UserRoles] ([UserId], [RoleId]) VALUES (@OwnerId, @OwnerRoleId);

DECLARE @Restaurants TABLE (Id uniqueidentifier, Name nvarchar(160), Slug nvarchar(180));
INSERT INTO @Restaurants VALUES
(NEWID(), 'Paradise Biryani', 'paradise-biryani'),
(NEWID(), 'Mehfil Restaurant', 'mehfil'),
(NEWID(), 'Pista House', 'pista-house');

INSERT INTO [Restaurants] ([Id], [OwnerId], [Name], [Slug], [Description], [AddressLine1], [City], [State], [Country], [PostalCode], [ContactPhone], [ContactEmail], [IsPublished], [CreatedDate])
SELECT Id, @OwnerId, Name, Slug, CONCAT(Name, ' sample public menu.'), 'Sample street', 'Hyderabad', 'Telangana', 'India', '500001', '+91-90000-00000', CONCAT(Slug, '@menuhub.local'), 1, SYSUTCDATETIME()
FROM @Restaurants;

DECLARE @CategoryNames TABLE (SortOrder int, Name nvarchar(140));
INSERT INTO @CategoryNames VALUES (1, 'Starters'), (2, 'Biryani'), (3, 'Main Course'), (4, 'Desserts');

DECLARE @Categories TABLE (Id uniqueidentifier, RestaurantId uniqueidentifier, SortOrder int, Name nvarchar(140));
INSERT INTO @Categories
SELECT NEWID(), r.Id, c.SortOrder, c.Name FROM @Restaurants r CROSS JOIN @CategoryNames c;

INSERT INTO [Categories] ([Id], [RestaurantId], [Name], [SortOrder], [IsActive], [CreatedDate])
SELECT Id, RestaurantId, Name, SortOrder, 1, SYSUTCDATETIME() FROM @Categories;

DECLARE @n int = 1;
WHILE @n <= 5
BEGIN
    INSERT INTO [MenuItems] ([Id], [RestaurantId], [CategoryId], [Name], [Description], [Price], [FoodType], [IsAvailable], [SortOrder], [CreatedDate])
    SELECT NEWID(), RestaurantId, Id, CONCAT(Name, ' Item ', @n), 'Sample menu item generated for demo data.', 99 + (@n * 25), CASE WHEN @n % 2 = 0 THEN 2 ELSE 1 END, 1, @n, SYSUTCDATETIME()
    FROM @Categories;
    SET @n += 1;
END;

INSERT INTO [RestaurantQR] ([Id], [RestaurantId], [PublicMenuUrl], [QrImagePath], [GeneratedDate], [CreatedDate])
SELECT NEWID(), Id, CONCAT('https://domain.com/restaurant/', Slug), CONCAT('uploads/qr/', Slug, '.png'), SYSUTCDATETIME(), SYSUTCDATETIME()
FROM @Restaurants;
