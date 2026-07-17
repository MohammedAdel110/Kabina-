using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Kabina.Persistence.Context;
using Kabina.Persistence.Repositories;

namespace Kabina.Persistence.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly KabinaDbContext _context;

    private IUserRepository? _users;
    private IGenericRepository<UserType>? _userTypes;
    private IGenericRepository<UserPhoneNumber>? _userPhoneNumbers;
    private IGenericRepository<Address>? _addresses;
    private IGenericRepository<Cooperative>? _cooperatives;
    private ICollectorRepository? _collectors;
    private IGenericRepository<Buyer>? _buyers;
    private IGenericRepository<WasteCategory>? _wasteCategories;
    private IGenericRepository<PickupRequestStatus>? _pickupRequestStatuses;
    private IGenericRepository<JobStatus>? _jobStatuses;
    private IGenericRepository<ListingStatus>? _listingStatuses;
    private IGenericRepository<BidStatus>? _bidStatuses;
    private IGenericRepository<PaymentStatus>? _paymentStatuses;
    private IPickupRequestRepository? _pickupRequests;
    private IGenericRepository<PickupRequestItem>? _pickupRequestItems;
    private IGenericRepository<Job>? _jobs;
    private IMaterialListingRepository? _materialListings;
    private IGenericRepository<Bid>? _bids;
    private IGenericRepository<Transaction>? _transactions;
    private IGenericRepository<Rating>? _ratings;

    public UnitOfWork(KabinaDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IGenericRepository<UserType> UserTypes => _userTypes ??= new GenericRepository<UserType>(_context);
    public IGenericRepository<UserPhoneNumber> UserPhoneNumbers => _userPhoneNumbers ??= new GenericRepository<UserPhoneNumber>(_context);
    public IGenericRepository<Address> Addresses => _addresses ??= new GenericRepository<Address>(_context);
    public IGenericRepository<Cooperative> Cooperatives => _cooperatives ??= new GenericRepository<Cooperative>(_context);
    public ICollectorRepository Collectors => _collectors ??= new CollectorRepository(_context);
    public IGenericRepository<Buyer> Buyers => _buyers ??= new GenericRepository<Buyer>(_context);
    public IGenericRepository<WasteCategory> WasteCategories => _wasteCategories ??= new GenericRepository<WasteCategory>(_context);
    public IGenericRepository<PickupRequestStatus> PickupRequestStatuses => _pickupRequestStatuses ??= new GenericRepository<PickupRequestStatus>(_context);
    public IGenericRepository<JobStatus> JobStatuses => _jobStatuses ??= new GenericRepository<JobStatus>(_context);
    public IGenericRepository<ListingStatus> ListingStatuses => _listingStatuses ??= new GenericRepository<ListingStatus>(_context);
    public IGenericRepository<BidStatus> BidStatuses => _bidStatuses ??= new GenericRepository<BidStatus>(_context);
    public IGenericRepository<PaymentStatus> PaymentStatuses => _paymentStatuses ??= new GenericRepository<PaymentStatus>(_context);
    public IPickupRequestRepository PickupRequests => _pickupRequests ??= new PickupRequestRepository(_context);
    public IGenericRepository<PickupRequestItem> PickupRequestItems => _pickupRequestItems ??= new GenericRepository<PickupRequestItem>(_context);
    public IGenericRepository<Job> Jobs => _jobs ??= new GenericRepository<Job>(_context);
    public IMaterialListingRepository MaterialListings => _materialListings ??= new MaterialListingRepository(_context);
    public IGenericRepository<Bid> Bids => _bids ??= new GenericRepository<Bid>(_context);
    public IGenericRepository<Transaction> Transactions => _transactions ??= new GenericRepository<Transaction>(_context);
    public IGenericRepository<Rating> Ratings => _ratings ??= new GenericRepository<Rating>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
