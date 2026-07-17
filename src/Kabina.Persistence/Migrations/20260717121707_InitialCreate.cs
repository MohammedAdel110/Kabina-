using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kabina.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Accounts");

            migrationBuilder.EnsureSchema(
                name: "Marketplace");

            migrationBuilder.EnsureSchema(
                name: "Ops");

            migrationBuilder.CreateTable(
                name: "BidStatuses",
                schema: "Marketplace",
                columns: table => new
                {
                    BidStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BidStatuses", x => x.BidStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Cooperatives",
                schema: "Ops",
                columns: table => new
                {
                    CooperativeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Governorate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cooperatives", x => x.CooperativeId);
                });

            migrationBuilder.CreateTable(
                name: "JobStatuses",
                schema: "Marketplace",
                columns: table => new
                {
                    JobStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobStatuses", x => x.JobStatusId);
                });

            migrationBuilder.CreateTable(
                name: "ListingStatuses",
                schema: "Marketplace",
                columns: table => new
                {
                    ListingStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingStatuses", x => x.ListingStatusId);
                });

            migrationBuilder.CreateTable(
                name: "PaymentStatuses",
                schema: "Marketplace",
                columns: table => new
                {
                    PaymentStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentStatuses", x => x.PaymentStatusId);
                });

            migrationBuilder.CreateTable(
                name: "PickupRequestStatuses",
                schema: "Marketplace",
                columns: table => new
                {
                    PickupRequestStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickupRequestStatuses", x => x.PickupRequestStatusId);
                });

            migrationBuilder.CreateTable(
                name: "UserTypes",
                schema: "Accounts",
                columns: table => new
                {
                    UserTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.UserTypeId);
                });

            migrationBuilder.CreateTable(
                name: "WasteCategories",
                schema: "Ops",
                columns: table => new
                {
                    WasteCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WasteCategories", x => x.WasteCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "Accounts",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserTypeId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NationalId = table.Column<string>(type: "nchar(14)", fixedLength: true, maxLength: 14, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.CheckConstraint("CK_User_NationalId_DigitsOnly", "[NationalId] LIKE REPLICATE('[0-9]', 14)");
                    table.ForeignKey(
                        name: "FK_Users_UserTypes_UserTypeId",
                        column: x => x.UserTypeId,
                        principalSchema: "Accounts",
                        principalTable: "UserTypes",
                        principalColumn: "UserTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Addresses",
                schema: "Accounts",
                columns: table => new
                {
                    AddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Governorate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    District = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StreetAddress = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Landmark = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.AddressId);
                    table.ForeignKey(
                        name: "FK_Addresses_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "Accounts",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Buyers",
                schema: "Ops",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CommercialRegistrationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TaxId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BuyerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buyers", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Buyers_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "Accounts",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Collectors",
                schema: "Ops",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CooperativeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TruckNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LicenseNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    VehicleType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    JoinedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Collectors", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Collectors_Cooperatives_CooperativeId",
                        column: x => x.CooperativeId,
                        principalSchema: "Ops",
                        principalTable: "Cooperatives",
                        principalColumn: "CooperativeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Collectors_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "Accounts",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserPhoneNumbers",
                schema: "Accounts",
                columns: table => new
                {
                    UserPhoneNumberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SlotNumber = table.Column<byte>(type: "tinyint", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nchar(11)", fixedLength: true, maxLength: 11, nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPhoneNumbers", x => x.UserPhoneNumberId);
                    table.CheckConstraint("CK_UserPhoneNumber_EgyptianMobile", "[PhoneNumber] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
                    table.CheckConstraint("CK_UserPhoneNumber_SlotNumber", "[SlotNumber] IN (1, 2)");
                    table.ForeignKey(
                        name: "FK_UserPhoneNumbers_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "Accounts",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PickupRequests",
                schema: "Marketplace",
                columns: table => new
                {
                    PickupRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HouseholdUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickupRequestStatusId = table.Column<int>(type: "int", nullable: false),
                    RequestedForUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRecurringWeekly = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickupRequests", x => x.PickupRequestId);
                    table.ForeignKey(
                        name: "FK_PickupRequests_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalSchema: "Accounts",
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PickupRequests_PickupRequestStatuses_PickupRequestStatusId",
                        column: x => x.PickupRequestStatusId,
                        principalSchema: "Marketplace",
                        principalTable: "PickupRequestStatuses",
                        principalColumn: "PickupRequestStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PickupRequests_Users_HouseholdUserId",
                        column: x => x.HouseholdUserId,
                        principalSchema: "Accounts",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialListings",
                schema: "Marketplace",
                columns: table => new
                {
                    MaterialListingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CollectorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WasteCategoryId = table.Column<int>(type: "int", nullable: false),
                    EstimatedWeightKg = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AskingPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    ListingStatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialListings", x => x.MaterialListingId);
                    table.CheckConstraint("CK_MaterialListing_WeightPositive", "[EstimatedWeightKg] > 0");
                    table.ForeignKey(
                        name: "FK_MaterialListings_Collectors_CollectorUserId",
                        column: x => x.CollectorUserId,
                        principalSchema: "Ops",
                        principalTable: "Collectors",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialListings_ListingStatuses_ListingStatusId",
                        column: x => x.ListingStatusId,
                        principalSchema: "Marketplace",
                        principalTable: "ListingStatuses",
                        principalColumn: "ListingStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialListings_WasteCategories_WasteCategoryId",
                        column: x => x.WasteCategoryId,
                        principalSchema: "Ops",
                        principalTable: "WasteCategories",
                        principalColumn: "WasteCategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                schema: "Marketplace",
                columns: table => new
                {
                    JobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickupRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CollectorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobStatusId = table.Column<int>(type: "int", nullable: false),
                    AcceptedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualWeightKg = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.JobId);
                    table.ForeignKey(
                        name: "FK_Jobs_Collectors_CollectorUserId",
                        column: x => x.CollectorUserId,
                        principalSchema: "Ops",
                        principalTable: "Collectors",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Jobs_JobStatuses_JobStatusId",
                        column: x => x.JobStatusId,
                        principalSchema: "Marketplace",
                        principalTable: "JobStatuses",
                        principalColumn: "JobStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Jobs_PickupRequests_PickupRequestId",
                        column: x => x.PickupRequestId,
                        principalSchema: "Marketplace",
                        principalTable: "PickupRequests",
                        principalColumn: "PickupRequestId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PickupRequestItems",
                schema: "Marketplace",
                columns: table => new
                {
                    PickupRequestItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickupRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WasteCategoryId = table.Column<int>(type: "int", nullable: false),
                    EstimatedWeightKg = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickupRequestItems", x => x.PickupRequestItemId);
                    table.ForeignKey(
                        name: "FK_PickupRequestItems_PickupRequests_PickupRequestId",
                        column: x => x.PickupRequestId,
                        principalSchema: "Marketplace",
                        principalTable: "PickupRequests",
                        principalColumn: "PickupRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PickupRequestItems_WasteCategories_WasteCategoryId",
                        column: x => x.WasteCategoryId,
                        principalSchema: "Ops",
                        principalTable: "WasteCategories",
                        principalColumn: "WasteCategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bids",
                schema: "Marketplace",
                columns: table => new
                {
                    BidId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialListingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BuyerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfferedPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    BidStatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bids", x => x.BidId);
                    table.CheckConstraint("CK_Bid_PricePositive", "[OfferedPrice] > 0");
                    table.ForeignKey(
                        name: "FK_Bids_BidStatuses_BidStatusId",
                        column: x => x.BidStatusId,
                        principalSchema: "Marketplace",
                        principalTable: "BidStatuses",
                        principalColumn: "BidStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bids_Buyers_BuyerUserId",
                        column: x => x.BuyerUserId,
                        principalSchema: "Ops",
                        principalTable: "Buyers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bids_MaterialListings_MaterialListingId",
                        column: x => x.MaterialListingId,
                        principalSchema: "Marketplace",
                        principalTable: "MaterialListings",
                        principalColumn: "MaterialListingId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                schema: "Marketplace",
                columns: table => new
                {
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialListingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BuyerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CollectorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FinalPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    PaymentStatusId = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TransactionDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.TransactionId);
                    table.CheckConstraint("CK_Transaction_PricePositive", "[FinalPrice] > 0");
                    table.ForeignKey(
                        name: "FK_Transactions_Buyers_BuyerUserId",
                        column: x => x.BuyerUserId,
                        principalSchema: "Ops",
                        principalTable: "Buyers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Collectors_CollectorUserId",
                        column: x => x.CollectorUserId,
                        principalSchema: "Ops",
                        principalTable: "Collectors",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_MaterialListings_MaterialListingId",
                        column: x => x.MaterialListingId,
                        principalSchema: "Marketplace",
                        principalTable: "MaterialListings",
                        principalColumn: "MaterialListingId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_PaymentStatuses_PaymentStatusId",
                        column: x => x.PaymentStatusId,
                        principalSchema: "Marketplace",
                        principalTable: "PaymentStatuses",
                        principalColumn: "PaymentStatusId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                schema: "Marketplace",
                columns: table => new
                {
                    RatingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HouseholdUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CollectorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Score = table.Column<byte>(type: "tinyint", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.RatingId);
                    table.CheckConstraint("CK_Rating_ScoreRange", "[Score] >= 1 AND [Score] <= 5");
                    table.ForeignKey(
                        name: "FK_Ratings_Collectors_CollectorUserId",
                        column: x => x.CollectorUserId,
                        principalSchema: "Ops",
                        principalTable: "Collectors",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ratings_Jobs_JobId",
                        column: x => x.JobId,
                        principalSchema: "Marketplace",
                        principalTable: "Jobs",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ratings_Users_HouseholdUserId",
                        column: x => x.HouseholdUserId,
                        principalSchema: "Accounts",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "Marketplace",
                table: "BidStatuses",
                columns: new[] { "BidStatusId", "Code", "CreatedAtUtc", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "PENDING", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 2, "ACCEPTED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 3, "REJECTED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 4, "WITHDRAWN", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                schema: "Marketplace",
                table: "JobStatuses",
                columns: new[] { "JobStatusId", "Code", "CreatedAtUtc", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "ASSIGNED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 2, "IN_PROGRESS", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 3, "COMPLETED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 4, "CANCELLED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                schema: "Marketplace",
                table: "ListingStatuses",
                columns: new[] { "ListingStatusId", "Code", "CreatedAtUtc", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "AVAILABLE", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 2, "RESERVED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 3, "SOLD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 4, "WITHDRAWN", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                schema: "Marketplace",
                table: "PaymentStatuses",
                columns: new[] { "PaymentStatusId", "Code", "CreatedAtUtc", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "UNPAID", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 2, "PAID", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 3, "DISPUTED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 4, "REFUNDED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                schema: "Marketplace",
                table: "PickupRequestStatuses",
                columns: new[] { "PickupRequestStatusId", "Code", "CreatedAtUtc", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "PENDING", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 2, "ACCEPTED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 3, "COMPLETED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { 4, "CANCELLED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                schema: "Accounts",
                table: "UserTypes",
                columns: new[] { "UserTypeId", "Code", "CreatedAtUtc", "NameAr", "NameEn", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "HOUSEHOLD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "أسرة", "Household", null },
                    { 2, "COLLECTOR", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "جامع قمامة", "Collector", null },
                    { 3, "BUYER", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "مشترٍ", "Buyer", null },
                    { 4, "ADMIN", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "مسؤول النظام", "Admin", null }
                });

            migrationBuilder.InsertData(
                schema: "Ops",
                table: "WasteCategories",
                columns: new[] { "WasteCategoryId", "Code", "CreatedAtUtc", "IsActive", "NameAr", "NameEn", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "PLASTIC", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "بلاستيك", "Plastic", null },
                    { 2, "PAPER", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "ورق", "Paper", null },
                    { 3, "METAL", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "معادن", "Metal", null },
                    { 4, "ORGANIC", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "عضوي", "Organic", null },
                    { 5, "EWASTE", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "نفايات إلكترونية", "E-Waste", null },
                    { 6, "OTHER", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "أخرى", "Other", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_UserId",
                schema: "Accounts",
                table: "Addresses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bids_BidStatusId",
                schema: "Marketplace",
                table: "Bids",
                column: "BidStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Bids_BuyerUserId",
                schema: "Marketplace",
                table: "Bids",
                column: "BuyerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bids_MaterialListingId_BuyerUserId",
                schema: "Marketplace",
                table: "Bids",
                columns: new[] { "MaterialListingId", "BuyerUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BidStatuses_Code",
                schema: "Marketplace",
                table: "BidStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_CommercialRegistrationNumber",
                schema: "Ops",
                table: "Buyers",
                column: "CommercialRegistrationNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_TaxId",
                schema: "Ops",
                table: "Buyers",
                column: "TaxId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Collectors_CooperativeId",
                schema: "Ops",
                table: "Collectors",
                column: "CooperativeId");

            migrationBuilder.CreateIndex(
                name: "IX_Collectors_LicenseNumber",
                schema: "Ops",
                table: "Collectors",
                column: "LicenseNumber",
                unique: true,
                filter: "[LicenseNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Collectors_TruckNumber",
                schema: "Ops",
                table: "Collectors",
                column: "TruckNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cooperatives_RegistrationNumber",
                schema: "Ops",
                table: "Cooperatives",
                column: "RegistrationNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_CollectorUserId",
                schema: "Marketplace",
                table: "Jobs",
                column: "CollectorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_JobStatusId",
                schema: "Marketplace",
                table: "Jobs",
                column: "JobStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_PickupRequestId",
                schema: "Marketplace",
                table: "Jobs",
                column: "PickupRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobStatuses_Code",
                schema: "Marketplace",
                table: "JobStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ListingStatuses_Code",
                schema: "Marketplace",
                table: "ListingStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialListings_CollectorUserId",
                schema: "Marketplace",
                table: "MaterialListings",
                column: "CollectorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialListings_ListingStatusId",
                schema: "Marketplace",
                table: "MaterialListings",
                column: "ListingStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialListings_WasteCategoryId",
                schema: "Marketplace",
                table: "MaterialListings",
                column: "WasteCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentStatuses_Code",
                schema: "Marketplace",
                table: "PaymentStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequestItems_PickupRequestId_WasteCategoryId",
                schema: "Marketplace",
                table: "PickupRequestItems",
                columns: new[] { "PickupRequestId", "WasteCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequestItems_WasteCategoryId",
                schema: "Marketplace",
                table: "PickupRequestItems",
                column: "WasteCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_AddressId",
                schema: "Marketplace",
                table: "PickupRequests",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_HouseholdUserId",
                schema: "Marketplace",
                table: "PickupRequests",
                column: "HouseholdUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_PickupRequestStatusId",
                schema: "Marketplace",
                table: "PickupRequests",
                column: "PickupRequestStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequestStatuses_Code",
                schema: "Marketplace",
                table: "PickupRequestStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_CollectorUserId",
                schema: "Marketplace",
                table: "Ratings",
                column: "CollectorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_HouseholdUserId",
                schema: "Marketplace",
                table: "Ratings",
                column: "HouseholdUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_JobId",
                schema: "Marketplace",
                table: "Ratings",
                column: "JobId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BuyerUserId",
                schema: "Marketplace",
                table: "Transactions",
                column: "BuyerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CollectorUserId",
                schema: "Marketplace",
                table: "Transactions",
                column: "CollectorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_MaterialListingId",
                schema: "Marketplace",
                table: "Transactions",
                column: "MaterialListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_PaymentStatusId",
                schema: "Marketplace",
                table: "Transactions",
                column: "PaymentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPhoneNumbers_PhoneNumber",
                schema: "Accounts",
                table: "UserPhoneNumbers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPhoneNumbers_UserId_SlotNumber",
                schema: "Accounts",
                table: "UserPhoneNumbers",
                columns: new[] { "UserId", "SlotNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "Accounts",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Users_NationalId",
                schema: "Accounts",
                table: "Users",
                column: "NationalId",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserTypeId",
                schema: "Accounts",
                table: "Users",
                column: "UserTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_Code",
                schema: "Accounts",
                table: "UserTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WasteCategories_Code",
                schema: "Ops",
                table: "WasteCategories",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bids",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "PickupRequestItems",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "Ratings",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "Transactions",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "UserPhoneNumbers",
                schema: "Accounts");

            migrationBuilder.DropTable(
                name: "BidStatuses",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "Jobs",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "Buyers",
                schema: "Ops");

            migrationBuilder.DropTable(
                name: "MaterialListings",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "PaymentStatuses",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "JobStatuses",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "PickupRequests",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "Collectors",
                schema: "Ops");

            migrationBuilder.DropTable(
                name: "ListingStatuses",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "WasteCategories",
                schema: "Ops");

            migrationBuilder.DropTable(
                name: "Addresses",
                schema: "Accounts");

            migrationBuilder.DropTable(
                name: "PickupRequestStatuses",
                schema: "Marketplace");

            migrationBuilder.DropTable(
                name: "Cooperatives",
                schema: "Ops");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "Accounts");

            migrationBuilder.DropTable(
                name: "UserTypes",
                schema: "Accounts");
        }
    }
}
