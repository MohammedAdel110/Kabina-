using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kabina.Persistence.Context;

public class KabinaDbContext : DbContext
{
    public KabinaDbContext(DbContextOptions<KabinaDbContext> options) : base(options) { }

    // Accounts
    public DbSet<UserType> UserTypes => Set<UserType>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserPhoneNumber> UserPhoneNumbers => Set<UserPhoneNumber>();
    public DbSet<Address> Addresses => Set<Address>();

    // Ops
    public DbSet<Cooperative> Cooperatives => Set<Cooperative>();
    public DbSet<Collector> Collectors => Set<Collector>();
    public DbSet<Buyer> Buyers => Set<Buyer>();
    public DbSet<WasteCategory> WasteCategories => Set<WasteCategory>();

    // Marketplace
    public DbSet<PickupRequestStatus> PickupRequestStatuses => Set<PickupRequestStatus>();
    public DbSet<JobStatus> JobStatuses => Set<JobStatus>();
    public DbSet<ListingStatus> ListingStatuses => Set<ListingStatus>();
    public DbSet<BidStatus> BidStatuses => Set<BidStatus>();
    public DbSet<PaymentStatus> PaymentStatuses => Set<PaymentStatus>();
    public DbSet<PickupRequest> PickupRequests => Set<PickupRequest>();
    public DbSet<PickupRequestItem> PickupRequestItems => Set<PickupRequestItem>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<MaterialListing> MaterialListings => Set<MaterialListing>();
    public DbSet<Bid> Bids => Set<Bid>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Rating> Ratings => Set<Rating>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KabinaDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAtUtc = utcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAtUtc = utcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
