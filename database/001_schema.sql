CREATE TABLE [Roles] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_Roles] PRIMARY KEY,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [Description] nvarchar(250) NULL
);

CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_Users] PRIMARY KEY,
    [FullName] nvarchar(150) NOT NULL,
    [IsActive] bit NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT 1,
    [CreatedDate] datetimeoffset NOT NULL CONSTRAINT [DF_Users_CreatedDate] DEFAULT SYSUTCDATETIME(),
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
    [AccessFailedCount] int NOT NULL
);

CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
CREATE INDEX [IX_Users_Email] ON [Users] ([Email]);

CREATE TABLE [UserRoles] (
    [UserId] uniqueidentifier NOT NULL,
    [RoleId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);

CREATE TABLE [Restaurants] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_Restaurants] PRIMARY KEY,
    [OwnerId] uniqueidentifier NOT NULL,
    [Name] nvarchar(160) NOT NULL,
    [Slug] nvarchar(180) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [LogoPath] nvarchar(max) NULL,
    [CoverImagePath] nvarchar(max) NULL,
    [AddressLine1] nvarchar(250) NOT NULL,
    [AddressLine2] nvarchar(250) NULL,
    [City] nvarchar(120) NOT NULL,
    [State] nvarchar(120) NOT NULL,
    [Country] nvarchar(120) NOT NULL,
    [PostalCode] nvarchar(20) NOT NULL,
    [ContactPhone] nvarchar(40) NOT NULL,
    [ContactEmail] nvarchar(180) NOT NULL,
    [WebsiteUrl] nvarchar(max) NULL,
    [OpeningHoursJson] nvarchar(max) NULL,
    [FacebookUrl] nvarchar(max) NULL,
    [InstagramUrl] nvarchar(max) NULL,
    [XUrl] nvarchar(max) NULL,
    [SeoTitle] nvarchar(max) NULL,
    [SeoDescription] nvarchar(max) NULL,
    [IsPublished] bit NOT NULL CONSTRAINT [DF_Restaurants_IsPublished] DEFAULT 0,
    [IsDeleted] bit NOT NULL CONSTRAINT [DF_Restaurants_IsDeleted] DEFAULT 0,
    [CreatedDate] datetimeoffset NOT NULL CONSTRAINT [DF_Restaurants_CreatedDate] DEFAULT SYSUTCDATETIME(),
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [FK_Restaurants_Users_OwnerId] FOREIGN KEY ([OwnerId]) REFERENCES [Users] ([Id])
);

CREATE UNIQUE INDEX [UX_Restaurants_Slug] ON [Restaurants] ([Slug]) WHERE [IsDeleted] = 0;
CREATE INDEX [IX_Restaurants_OwnerId] ON [Restaurants] ([OwnerId]);

CREATE TABLE [RestaurantImages] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_RestaurantImages] PRIMARY KEY,
    [RestaurantId] uniqueidentifier NOT NULL,
    [FilePath] nvarchar(500) NOT NULL,
    [AltText] nvarchar(250) NULL,
    [ImageType] int NOT NULL,
    [SortOrder] int NOT NULL,
    [IsDeleted] bit NOT NULL CONSTRAINT [DF_RestaurantImages_IsDeleted] DEFAULT 0,
    [CreatedDate] datetimeoffset NOT NULL CONSTRAINT [DF_RestaurantImages_CreatedDate] DEFAULT SYSUTCDATETIME(),
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [FK_RestaurantImages_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_RestaurantImages_RestaurantId] ON [RestaurantImages] ([RestaurantId]);

CREATE TABLE [Categories] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_Categories] PRIMARY KEY,
    [RestaurantId] uniqueidentifier NOT NULL,
    [Name] nvarchar(140) NOT NULL,
    [Description] nvarchar(500) NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL CONSTRAINT [DF_Categories_IsActive] DEFAULT 1,
    [IsDeleted] bit NOT NULL CONSTRAINT [DF_Categories_IsDeleted] DEFAULT 0,
    [CreatedDate] datetimeoffset NOT NULL CONSTRAINT [DF_Categories_CreatedDate] DEFAULT SYSUTCDATETIME(),
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [FK_Categories_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Categories_Restaurant_SortOrder] ON [Categories] ([RestaurantId], [SortOrder]);

CREATE TABLE [MenuItems] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_MenuItems] PRIMARY KEY,
    [RestaurantId] uniqueidentifier NOT NULL,
    [CategoryId] uniqueidentifier NOT NULL,
    [Name] nvarchar(160) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [Price] decimal(18,2) NOT NULL,
    [FoodType] int NOT NULL,
    [IsAvailable] bit NOT NULL CONSTRAINT [DF_MenuItems_IsAvailable] DEFAULT 1,
    [ImagePath] nvarchar(500) NULL,
    [SortOrder] int NOT NULL,
    [IsDeleted] bit NOT NULL CONSTRAINT [DF_MenuItems_IsDeleted] DEFAULT 0,
    [CreatedDate] datetimeoffset NOT NULL CONSTRAINT [DF_MenuItems_CreatedDate] DEFAULT SYSUTCDATETIME(),
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [FK_MenuItems_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_MenuItems_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id])
);

CREATE INDEX [IX_MenuItems_Restaurant_Category_SortOrder] ON [MenuItems] ([RestaurantId], [CategoryId], [SortOrder]);
CREATE INDEX [IX_MenuItems_CategoryId] ON [MenuItems] ([CategoryId]);

CREATE TABLE [RestaurantQR] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_RestaurantQR] PRIMARY KEY,
    [RestaurantId] uniqueidentifier NOT NULL,
    [PublicMenuUrl] nvarchar(500) NOT NULL,
    [QrImagePath] nvarchar(500) NOT NULL,
    [DownloadCount] int NOT NULL CONSTRAINT [DF_RestaurantQR_DownloadCount] DEFAULT 0,
    [GeneratedDate] datetimeoffset NOT NULL CONSTRAINT [DF_RestaurantQR_GeneratedDate] DEFAULT SYSUTCDATETIME(),
    [IsDeleted] bit NOT NULL CONSTRAINT [DF_RestaurantQR_IsDeleted] DEFAULT 0,
    [CreatedDate] datetimeoffset NOT NULL CONSTRAINT [DF_RestaurantQR_CreatedDate] DEFAULT SYSUTCDATETIME(),
    [UpdatedDate] datetimeoffset NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [DeletedDate] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [FK_RestaurantQR_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [UX_RestaurantQR_RestaurantId] ON [RestaurantQR] ([RestaurantId]);

CREATE TABLE [RestaurantViews] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_RestaurantViews] PRIMARY KEY,
    [RestaurantId] uniqueidentifier NOT NULL,
    [ViewedDate] datetimeoffset NOT NULL CONSTRAINT [DF_RestaurantViews_ViewedDate] DEFAULT SYSUTCDATETIME(),
    [IpAddressHash] nvarchar(128) NULL,
    [UserAgent] nvarchar(500) NULL,
    [Referrer] nvarchar(500) NULL,
    CONSTRAINT [FK_RestaurantViews_Restaurants_RestaurantId] FOREIGN KEY ([RestaurantId]) REFERENCES [Restaurants] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_RestaurantViews_Restaurant_Date] ON [RestaurantViews] ([RestaurantId], [ViewedDate]);

CREATE TABLE [AuditLogs] (
    [Id] uniqueidentifier NOT NULL CONSTRAINT [PK_AuditLogs] PRIMARY KEY,
    [EntityName] nvarchar(200) NOT NULL,
    [EntityId] nvarchar(80) NOT NULL,
    [Action] nvarchar(80) NOT NULL,
    [OldValuesJson] nvarchar(max) NULL,
    [NewValuesJson] nvarchar(max) NULL,
    [UserId] nvarchar(80) NULL,
    [CreatedDate] datetimeoffset NOT NULL CONSTRAINT [DF_AuditLogs_CreatedDate] DEFAULT SYSUTCDATETIME()
);

CREATE INDEX [IX_AuditLogs_Entity_Date] ON [AuditLogs] ([EntityName], [EntityId], [CreatedDate]);
