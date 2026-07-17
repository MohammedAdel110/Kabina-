using Kabina.Domain.Entities;

namespace Kabina.Domain.Contracts;

public interface IUnitOfWork : IAsyncDisposable
{
    IUserRepository Users { get; }
    IGenericRepository<UserType> UserTypes { get; }
    IGenericRepository<UserPhoneNumber> UserPhoneNumbers { get; }
    IGenericRepository<Address> Addresses { get; }
    IGenericRepository<Cooperative> Cooperatives { get; }
    ICollectorRepository Collectors { get; }
    IGenericRepository<Buyer> Buyers { get; }
    IGenericRepository<WasteCategory> WasteCategories { get; }
    IGenericRepository<PickupRequestStatus> PickupRequestStatuses { get; }
    IGenericRepository<JobStatus> JobStatuses { get; }
    IGenericRepository<ListingStatus> ListingStatuses { get; }
    IGenericRepository<BidStatus> BidStatuses { get; }
    IGenericRepository<PaymentStatus> PaymentStatuses { get; }
    IPickupRequestRepository PickupRequests { get; }
    IGenericRepository<PickupRequestItem> PickupRequestItems { get; }
    IGenericRepository<Job> Jobs { get; }
    IMaterialListingRepository MaterialListings { get; }
    IGenericRepository<Bid> Bids { get; }
    IGenericRepository<Transaction> Transactions { get; }
    IGenericRepository<Rating> Ratings { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
