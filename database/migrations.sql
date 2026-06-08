Build started...
Build succeeded.
Falling back to LocalDB for development because localhost:1433 was not reachable.
[23:10:36 WRN] Entity 'Restaurant' has a global query filter defined and is the required end of a relationship with the entity 'RestaurantView'. This may lead to unexpected results when the required entity is filtered out. Either configure the navigation as optional, or define matching query filters for both entities in the navigation. See https://go.microsoft.com/fwlink/?linkid=2131316 for more information.
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [AuditLogs] (
    [Id] uniqueidentifier NOT NULL,
    [EntityName] nvarchar(200) NOT NULL,
    [EntityId] nvarchar(80) NOT NULL,
    [Action] nvarchar(80) NOT NULL,
    [OldValuesJson] nvarchar(max) NULL,
    [NewValuesJson] nvarchar(max) NULL,
    [UserId] nvarchar(80) NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Roles] (
    [Id] uniqueidentifier NOT NULL,
    [Description] nvarchar(250) NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL,
    [FullName] nvarchar(150) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    [UpdatedDate] datetimeoffset NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] uniqueidentifier NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] uniqueidentifier NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] uniqueidentifier NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Restaurants] (
    [Id] uniqueidentifier NOT NULL,
    [OwnerUserId] uniqueidentifier NOT NULL,
    [RestaurantName] nvarchar(160) NOT NULL,
    [Slug] nvarchar(180) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [LogoUrl] nvarchar(500) NULL,
    [CoverImageUrl] nvarchar(500) NULL,
    [Address] nvarchar(250) NOT NULL,
    [City] nvarchar(120) NOT NULL,
    [State] nvarchar(120) NOT NULL,
    [Country] nvarchar(120) NOT NULL,
    [PostalCode] nvarchar(20) NOT NULL,
    [PhoneNumber] nvarchar(40) NOT NULL,
    [Email] nvarchar(180) NOT NULL,
    [Website] nvarchar(500) NULL,
    [OpeningTime] time NULL,
    [ClosingTime] time NULL,
    [FacebookUrl] nvarchar(500) NULL,
    [InstagramUrl] nvarchar(500) NULL,
    [TwitterUrl] nvarchar(500) NULL,
    [SeoTitle] nvarchar(160) NULL,
    [SeoDescription] nvarchar(160) NULL,
    [IsPublished] bit NOT NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Restaurants] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Restaurants_Users_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [UserRoles] (
    [UserId] uniqueidentifier NOT NULL,
    [RoleId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Categories] (
    [Id] uniqueidentifier NOT NULL,
    [RestaurantId] uniqueidentifier NOT NULL,
    [Name] nvarchar(140) NOT NULL,
    [Description] nvarchar(500) NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Categories_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [RestaurantImages] (
    [Id] uniqueidentifier NOT NULL,
    [RestaurantId] uniqueidentifier NOT NULL,
    [FilePath] nvarchar(500) NOT NULL,
    [AltText] nvarchar(250) NULL,
    [ImageType] int NOT NULL,
    [SortOrder] int NOT NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_RestaurantImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RestaurantImages_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [RestaurantQR] (
    [Id] uniqueidentifier NOT NULL,
    [RestaurantId] uniqueidentifier NOT NULL,
    [PublicMenuUrl] nvarchar(500) NOT NULL,
    [QrImagePath] nvarchar(500) NOT NULL,
    [DownloadCount] int NOT NULL,
    [GeneratedDate] datetimeoffset NOT NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_RestaurantQR] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RestaurantQR_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [RestaurantViews] (
    [Id] uniqueidentifier NOT NULL,
    [RestaurantId] uniqueidentifier NOT NULL,
    [ViewedDate] datetimeoffset NOT NULL,
    [IpAddressHash] nvarchar(128) NULL,
    [UserAgent] nvarchar(500) NULL,
    [Referrer] nvarchar(500) NULL,
    CONSTRAINT [PK_RestaurantViews] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RestaurantViews_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [MenuItems] (
    [Id] uniqueidentifier NOT NULL,
    [RestaurantId] uniqueidentifier NOT NULL,
    [CategoryId] uniqueidentifier NOT NULL,
    [Name] nvarchar(160) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [Price] decimal(18,2) NOT NULL,
    [FoodType] int NOT NULL,
    [IsAvailable] bit NOT NULL,
    [ImagePath] nvarchar(500) NULL,
    [SortOrder] int NOT NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_MenuItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MenuItems_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_MenuItems_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE NO ACTION
);
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AuditLogs_Entity_Date] ON [AuditLogs] ([EntityName], [EntityId], [CreatedDate]);
GO

CREATE INDEX [IX_Categories_Restaurant_SortOrder] ON [Categories] ([RestaurantId], [SortOrder]);
GO

CREATE INDEX [IX_MenuItems_CategoryId] ON [MenuItems] ([CategoryId]);
GO

CREATE INDEX [IX_MenuItems_Restaurant_Category_SortOrder] ON [MenuItems] ([RestaurantId], [CategoryId], [SortOrder]);
GO

CREATE INDEX [IX_RestaurantImages_RestaurantId] ON [RestaurantImages] ([RestaurantId]);
GO

CREATE UNIQUE INDEX [UX_RestaurantQR_RestaurantId] ON [RestaurantQR] ([RestaurantId]);
GO

CREATE INDEX [IX_Restaurants_OwnerUserId] ON [Restaurants] ([OwnerUserId]);
GO

CREATE UNIQUE INDEX [UX_Restaurants_Slug] ON [Restaurants] ([Slug]);
GO

CREATE INDEX [IX_RestaurantViews_Restaurant_Date] ON [RestaurantViews] ([RestaurantId], [ViewedDate]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
GO

CREATE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260608173850_Initial', N'8.0.13');
GO

COMMIT;
GO


