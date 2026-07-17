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

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'Accounts') IS NULL EXEC(N'CREATE SCHEMA [Accounts];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'Marketplace') IS NULL EXEC(N'CREATE SCHEMA [Marketplace];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'Ops') IS NULL EXEC(N'CREATE SCHEMA [Ops];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[BidStatuses] (
        [BidStatusId] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_BidStatuses] PRIMARY KEY ([BidStatusId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Ops].[Cooperatives] (
        [CooperativeId] uniqueidentifier NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [RegistrationNumber] nvarchar(50) NOT NULL,
        [Governorate] nvarchar(100) NOT NULL,
        [ContactPhoneNumber] nvarchar(20) NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Cooperatives] PRIMARY KEY ([CooperativeId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[JobStatuses] (
        [JobStatusId] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_JobStatuses] PRIMARY KEY ([JobStatusId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[ListingStatuses] (
        [ListingStatusId] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_ListingStatuses] PRIMARY KEY ([ListingStatusId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[PaymentStatuses] (
        [PaymentStatusId] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_PaymentStatuses] PRIMARY KEY ([PaymentStatusId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[PickupRequestStatuses] (
        [PickupRequestStatusId] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_PickupRequestStatuses] PRIMARY KEY ([PickupRequestStatusId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Accounts].[UserTypes] (
        [UserTypeId] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [NameEn] nvarchar(50) NOT NULL,
        [NameAr] nvarchar(50) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_UserTypes] PRIMARY KEY ([UserTypeId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Ops].[WasteCategories] (
        [WasteCategoryId] int NOT NULL IDENTITY,
        [Code] nvarchar(30) NOT NULL,
        [NameEn] nvarchar(50) NOT NULL,
        [NameAr] nvarchar(50) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_WasteCategories] PRIMARY KEY ([WasteCategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Accounts].[Users] (
        [UserId] uniqueidentifier NOT NULL,
        [UserTypeId] int NOT NULL,
        [FullName] nvarchar(200) NOT NULL,
        [NationalId] nchar(14) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [PasswordHash] nvarchar(500) NOT NULL,
        [IsEmailVerified] bit NOT NULL DEFAULT CAST(0 AS bit),
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
        CONSTRAINT [CK_User_NationalId_DigitsOnly] CHECK ([NationalId] LIKE REPLICATE('[0-9]', 14)),
        CONSTRAINT [FK_Users_UserTypes_UserTypeId] FOREIGN KEY ([UserTypeId]) REFERENCES [Accounts].[UserTypes] ([UserTypeId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Accounts].[Addresses] (
        [AddressId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Governorate] nvarchar(100) NOT NULL,
        [City] nvarchar(100) NOT NULL,
        [District] nvarchar(100) NULL,
        [StreetAddress] nvarchar(300) NOT NULL,
        [Landmark] nvarchar(200) NULL,
        [Latitude] decimal(9,6) NULL,
        [Longitude] decimal(9,6) NULL,
        [IsDefault] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Addresses] PRIMARY KEY ([AddressId]),
        CONSTRAINT [FK_Addresses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Accounts].[Users] ([UserId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Ops].[Buyers] (
        [UserId] uniqueidentifier NOT NULL,
        [CompanyName] nvarchar(200) NOT NULL,
        [CommercialRegistrationNumber] nvarchar(50) NOT NULL,
        [TaxId] nvarchar(50) NOT NULL,
        [BuyerType] nvarchar(50) NOT NULL,
        [IsVerified] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Buyers] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_Buyers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Accounts].[Users] ([UserId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Ops].[Collectors] (
        [UserId] uniqueidentifier NOT NULL,
        [CooperativeId] uniqueidentifier NULL,
        [TruckNumber] nvarchar(30) NOT NULL,
        [LicenseNumber] nvarchar(30) NULL,
        [VehicleType] nvarchar(50) NULL,
        [JoinedAtUtc] datetime2 NOT NULL,
        [IsVerified] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Collectors] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_Collectors_Cooperatives_CooperativeId] FOREIGN KEY ([CooperativeId]) REFERENCES [Ops].[Cooperatives] ([CooperativeId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Collectors_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Accounts].[Users] ([UserId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Accounts].[UserPhoneNumbers] (
        [UserPhoneNumberId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [SlotNumber] tinyint NOT NULL,
        [PhoneNumber] nchar(11) NOT NULL,
        [IsVerified] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_UserPhoneNumbers] PRIMARY KEY ([UserPhoneNumberId]),
        CONSTRAINT [CK_UserPhoneNumber_EgyptianMobile] CHECK ([PhoneNumber] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
        CONSTRAINT [CK_UserPhoneNumber_SlotNumber] CHECK ([SlotNumber] IN (1, 2)),
        CONSTRAINT [FK_UserPhoneNumbers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Accounts].[Users] ([UserId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[PickupRequests] (
        [PickupRequestId] uniqueidentifier NOT NULL,
        [HouseholdUserId] uniqueidentifier NOT NULL,
        [AddressId] uniqueidentifier NOT NULL,
        [PickupRequestStatusId] int NOT NULL,
        [RequestedForUtc] datetime2 NOT NULL,
        [IsRecurringWeekly] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PickupRequests] PRIMARY KEY ([PickupRequestId]),
        CONSTRAINT [FK_PickupRequests_Addresses_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [Accounts].[Addresses] ([AddressId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PickupRequests_PickupRequestStatuses_PickupRequestStatusId] FOREIGN KEY ([PickupRequestStatusId]) REFERENCES [Marketplace].[PickupRequestStatuses] ([PickupRequestStatusId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PickupRequests_Users_HouseholdUserId] FOREIGN KEY ([HouseholdUserId]) REFERENCES [Accounts].[Users] ([UserId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[MaterialListings] (
        [MaterialListingId] uniqueidentifier NOT NULL,
        [CollectorUserId] uniqueidentifier NOT NULL,
        [WasteCategoryId] int NOT NULL,
        [EstimatedWeightKg] decimal(8,2) NOT NULL,
        [PhotoUrl] nvarchar(500) NULL,
        [AskingPrice] decimal(10,2) NULL,
        [ListingStatusId] int NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MaterialListings] PRIMARY KEY ([MaterialListingId]),
        CONSTRAINT [CK_MaterialListing_WeightPositive] CHECK ([EstimatedWeightKg] > 0),
        CONSTRAINT [FK_MaterialListings_Collectors_CollectorUserId] FOREIGN KEY ([CollectorUserId]) REFERENCES [Ops].[Collectors] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MaterialListings_ListingStatuses_ListingStatusId] FOREIGN KEY ([ListingStatusId]) REFERENCES [Marketplace].[ListingStatuses] ([ListingStatusId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MaterialListings_WasteCategories_WasteCategoryId] FOREIGN KEY ([WasteCategoryId]) REFERENCES [Ops].[WasteCategories] ([WasteCategoryId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[Jobs] (
        [JobId] uniqueidentifier NOT NULL,
        [PickupRequestId] uniqueidentifier NOT NULL,
        [CollectorUserId] uniqueidentifier NOT NULL,
        [JobStatusId] int NOT NULL,
        [AcceptedAtUtc] datetime2 NULL,
        [CompletedAtUtc] datetime2 NULL,
        [ActualWeightKg] decimal(8,2) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Jobs] PRIMARY KEY ([JobId]),
        CONSTRAINT [FK_Jobs_Collectors_CollectorUserId] FOREIGN KEY ([CollectorUserId]) REFERENCES [Ops].[Collectors] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Jobs_JobStatuses_JobStatusId] FOREIGN KEY ([JobStatusId]) REFERENCES [Marketplace].[JobStatuses] ([JobStatusId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Jobs_PickupRequests_PickupRequestId] FOREIGN KEY ([PickupRequestId]) REFERENCES [Marketplace].[PickupRequests] ([PickupRequestId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[PickupRequestItems] (
        [PickupRequestItemId] uniqueidentifier NOT NULL,
        [PickupRequestId] uniqueidentifier NOT NULL,
        [WasteCategoryId] int NOT NULL,
        [EstimatedWeightKg] decimal(8,2) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_PickupRequestItems] PRIMARY KEY ([PickupRequestItemId]),
        CONSTRAINT [FK_PickupRequestItems_PickupRequests_PickupRequestId] FOREIGN KEY ([PickupRequestId]) REFERENCES [Marketplace].[PickupRequests] ([PickupRequestId]) ON DELETE CASCADE,
        CONSTRAINT [FK_PickupRequestItems_WasteCategories_WasteCategoryId] FOREIGN KEY ([WasteCategoryId]) REFERENCES [Ops].[WasteCategories] ([WasteCategoryId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[Bids] (
        [BidId] uniqueidentifier NOT NULL,
        [MaterialListingId] uniqueidentifier NOT NULL,
        [BuyerUserId] uniqueidentifier NOT NULL,
        [OfferedPrice] decimal(10,2) NOT NULL,
        [BidStatusId] int NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Bids] PRIMARY KEY ([BidId]),
        CONSTRAINT [CK_Bid_PricePositive] CHECK ([OfferedPrice] > 0),
        CONSTRAINT [FK_Bids_BidStatuses_BidStatusId] FOREIGN KEY ([BidStatusId]) REFERENCES [Marketplace].[BidStatuses] ([BidStatusId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Bids_Buyers_BuyerUserId] FOREIGN KEY ([BuyerUserId]) REFERENCES [Ops].[Buyers] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Bids_MaterialListings_MaterialListingId] FOREIGN KEY ([MaterialListingId]) REFERENCES [Marketplace].[MaterialListings] ([MaterialListingId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[Transactions] (
        [TransactionId] uniqueidentifier NOT NULL,
        [MaterialListingId] uniqueidentifier NOT NULL,
        [BuyerUserId] uniqueidentifier NOT NULL,
        [CollectorUserId] uniqueidentifier NOT NULL,
        [FinalPrice] decimal(10,2) NOT NULL,
        [PaymentStatusId] int NOT NULL,
        [PaymentMethod] nvarchar(30) NULL,
        [TransactionDateUtc] datetime2 NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY ([TransactionId]),
        CONSTRAINT [CK_Transaction_PricePositive] CHECK ([FinalPrice] > 0),
        CONSTRAINT [FK_Transactions_Buyers_BuyerUserId] FOREIGN KEY ([BuyerUserId]) REFERENCES [Ops].[Buyers] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transactions_Collectors_CollectorUserId] FOREIGN KEY ([CollectorUserId]) REFERENCES [Ops].[Collectors] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transactions_MaterialListings_MaterialListingId] FOREIGN KEY ([MaterialListingId]) REFERENCES [Marketplace].[MaterialListings] ([MaterialListingId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transactions_PaymentStatuses_PaymentStatusId] FOREIGN KEY ([PaymentStatusId]) REFERENCES [Marketplace].[PaymentStatuses] ([PaymentStatusId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE TABLE [Marketplace].[Ratings] (
        [RatingId] uniqueidentifier NOT NULL,
        [JobId] uniqueidentifier NOT NULL,
        [HouseholdUserId] uniqueidentifier NOT NULL,
        [CollectorUserId] uniqueidentifier NOT NULL,
        [Score] tinyint NOT NULL,
        [Comment] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Ratings] PRIMARY KEY ([RatingId]),
        CONSTRAINT [CK_Rating_ScoreRange] CHECK ([Score] >= 1 AND [Score] <= 5),
        CONSTRAINT [FK_Ratings_Collectors_CollectorUserId] FOREIGN KEY ([CollectorUserId]) REFERENCES [Ops].[Collectors] ([UserId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Ratings_Jobs_JobId] FOREIGN KEY ([JobId]) REFERENCES [Marketplace].[Jobs] ([JobId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Ratings_Users_HouseholdUserId] FOREIGN KEY ([HouseholdUserId]) REFERENCES [Accounts].[Users] ([UserId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'BidStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[BidStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[BidStatuses] ON;
    EXEC(N'INSERT INTO [Marketplace].[BidStatuses] ([BidStatusId], [Code], [CreatedAtUtc], [UpdatedAtUtc])
    VALUES (1, N''PENDING'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (2, N''ACCEPTED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (3, N''REJECTED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (4, N''WITHDRAWN'', ''2024-01-01T00:00:00.0000000Z'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'BidStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[BidStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[BidStatuses] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'JobStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[JobStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[JobStatuses] ON;
    EXEC(N'INSERT INTO [Marketplace].[JobStatuses] ([JobStatusId], [Code], [CreatedAtUtc], [UpdatedAtUtc])
    VALUES (1, N''ASSIGNED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (2, N''IN_PROGRESS'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (3, N''COMPLETED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (4, N''CANCELLED'', ''2024-01-01T00:00:00.0000000Z'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'JobStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[JobStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[JobStatuses] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ListingStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[ListingStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[ListingStatuses] ON;
    EXEC(N'INSERT INTO [Marketplace].[ListingStatuses] ([ListingStatusId], [Code], [CreatedAtUtc], [UpdatedAtUtc])
    VALUES (1, N''AVAILABLE'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (2, N''RESERVED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (3, N''SOLD'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (4, N''WITHDRAWN'', ''2024-01-01T00:00:00.0000000Z'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ListingStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[ListingStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[ListingStatuses] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PaymentStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[PaymentStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[PaymentStatuses] ON;
    EXEC(N'INSERT INTO [Marketplace].[PaymentStatuses] ([PaymentStatusId], [Code], [CreatedAtUtc], [UpdatedAtUtc])
    VALUES (1, N''UNPAID'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (2, N''PAID'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (3, N''DISPUTED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (4, N''REFUNDED'', ''2024-01-01T00:00:00.0000000Z'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PaymentStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[PaymentStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[PaymentStatuses] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PickupRequestStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[PickupRequestStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[PickupRequestStatuses] ON;
    EXEC(N'INSERT INTO [Marketplace].[PickupRequestStatuses] ([PickupRequestStatusId], [Code], [CreatedAtUtc], [UpdatedAtUtc])
    VALUES (1, N''PENDING'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (2, N''ACCEPTED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (3, N''COMPLETED'', ''2024-01-01T00:00:00.0000000Z'', NULL),
    (4, N''CANCELLED'', ''2024-01-01T00:00:00.0000000Z'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PickupRequestStatusId', N'Code', N'CreatedAtUtc', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Marketplace].[PickupRequestStatuses]'))
        SET IDENTITY_INSERT [Marketplace].[PickupRequestStatuses] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserTypeId', N'Code', N'CreatedAtUtc', N'NameAr', N'NameEn', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Accounts].[UserTypes]'))
        SET IDENTITY_INSERT [Accounts].[UserTypes] ON;
    EXEC(N'INSERT INTO [Accounts].[UserTypes] ([UserTypeId], [Code], [CreatedAtUtc], [NameAr], [NameEn], [UpdatedAtUtc])
    VALUES (1, N''HOUSEHOLD'', ''2024-01-01T00:00:00.0000000Z'', N''أسرة'', N''Household'', NULL),
    (2, N''COLLECTOR'', ''2024-01-01T00:00:00.0000000Z'', N''جامع قمامة'', N''Collector'', NULL),
    (3, N''BUYER'', ''2024-01-01T00:00:00.0000000Z'', N''مشترٍ'', N''Buyer'', NULL),
    (4, N''ADMIN'', ''2024-01-01T00:00:00.0000000Z'', N''مسؤول النظام'', N''Admin'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserTypeId', N'Code', N'CreatedAtUtc', N'NameAr', N'NameEn', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Accounts].[UserTypes]'))
        SET IDENTITY_INSERT [Accounts].[UserTypes] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'WasteCategoryId', N'Code', N'CreatedAtUtc', N'IsActive', N'NameAr', N'NameEn', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Ops].[WasteCategories]'))
        SET IDENTITY_INSERT [Ops].[WasteCategories] ON;
    EXEC(N'INSERT INTO [Ops].[WasteCategories] ([WasteCategoryId], [Code], [CreatedAtUtc], [IsActive], [NameAr], [NameEn], [UpdatedAtUtc])
    VALUES (1, N''PLASTIC'', ''2024-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''بلاستيك'', N''Plastic'', NULL),
    (2, N''PAPER'', ''2024-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''ورق'', N''Paper'', NULL),
    (3, N''METAL'', ''2024-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''معادن'', N''Metal'', NULL),
    (4, N''ORGANIC'', ''2024-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''عضوي'', N''Organic'', NULL),
    (5, N''EWASTE'', ''2024-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''نفايات إلكترونية'', N''E-Waste'', NULL),
    (6, N''OTHER'', ''2024-01-01T00:00:00.0000000Z'', CAST(1 AS bit), N''أخرى'', N''Other'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'WasteCategoryId', N'Code', N'CreatedAtUtc', N'IsActive', N'NameAr', N'NameEn', N'UpdatedAtUtc') AND [object_id] = OBJECT_ID(N'[Ops].[WasteCategories]'))
        SET IDENTITY_INSERT [Ops].[WasteCategories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Addresses_UserId] ON [Accounts].[Addresses] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bids_BidStatusId] ON [Marketplace].[Bids] ([BidStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bids_BuyerUserId] ON [Marketplace].[Bids] ([BuyerUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Bids_MaterialListingId_BuyerUserId] ON [Marketplace].[Bids] ([MaterialListingId], [BuyerUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BidStatuses_Code] ON [Marketplace].[BidStatuses] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Buyers_CommercialRegistrationNumber] ON [Ops].[Buyers] ([CommercialRegistrationNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Buyers_TaxId] ON [Ops].[Buyers] ([TaxId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Collectors_CooperativeId] ON [Ops].[Collectors] ([CooperativeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Collectors_LicenseNumber] ON [Ops].[Collectors] ([LicenseNumber]) WHERE [LicenseNumber] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Collectors_TruckNumber] ON [Ops].[Collectors] ([TruckNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cooperatives_RegistrationNumber] ON [Ops].[Cooperatives] ([RegistrationNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Jobs_CollectorUserId] ON [Marketplace].[Jobs] ([CollectorUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Jobs_JobStatusId] ON [Marketplace].[Jobs] ([JobStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Jobs_PickupRequestId] ON [Marketplace].[Jobs] ([PickupRequestId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_JobStatuses_Code] ON [Marketplace].[JobStatuses] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ListingStatuses_Code] ON [Marketplace].[ListingStatuses] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialListings_CollectorUserId] ON [Marketplace].[MaterialListings] ([CollectorUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialListings_ListingStatusId] ON [Marketplace].[MaterialListings] ([ListingStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaterialListings_WasteCategoryId] ON [Marketplace].[MaterialListings] ([WasteCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PaymentStatuses_Code] ON [Marketplace].[PaymentStatuses] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PickupRequestItems_PickupRequestId_WasteCategoryId] ON [Marketplace].[PickupRequestItems] ([PickupRequestId], [WasteCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PickupRequestItems_WasteCategoryId] ON [Marketplace].[PickupRequestItems] ([WasteCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PickupRequests_AddressId] ON [Marketplace].[PickupRequests] ([AddressId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PickupRequests_HouseholdUserId] ON [Marketplace].[PickupRequests] ([HouseholdUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PickupRequests_PickupRequestStatusId] ON [Marketplace].[PickupRequests] ([PickupRequestStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PickupRequestStatuses_Code] ON [Marketplace].[PickupRequestStatuses] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Ratings_CollectorUserId] ON [Marketplace].[Ratings] ([CollectorUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Ratings_HouseholdUserId] ON [Marketplace].[Ratings] ([HouseholdUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Ratings_JobId] ON [Marketplace].[Ratings] ([JobId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transactions_BuyerUserId] ON [Marketplace].[Transactions] ([BuyerUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transactions_CollectorUserId] ON [Marketplace].[Transactions] ([CollectorUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Transactions_MaterialListingId] ON [Marketplace].[Transactions] ([MaterialListingId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transactions_PaymentStatusId] ON [Marketplace].[Transactions] ([PaymentStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserPhoneNumbers_PhoneNumber] ON [Accounts].[UserPhoneNumbers] ([PhoneNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserPhoneNumbers_UserId_SlotNumber] ON [Accounts].[UserPhoneNumbers] ([UserId], [SlotNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Users_Email] ON [Accounts].[Users] ([Email]) WHERE [IsDeleted] = 0');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Users_NationalId] ON [Accounts].[Users] ([NationalId]) WHERE [IsDeleted] = 0');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_UserTypeId] ON [Accounts].[Users] ([UserTypeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserTypes_Code] ON [Accounts].[UserTypes] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WasteCategories_Code] ON [Ops].[WasteCategories] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717121707_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260717121707_InitialCreate', N'8.0.29');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260717123648_Phase7Updates'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260717123648_Phase7Updates', N'8.0.29');
END;
GO

COMMIT;
GO

