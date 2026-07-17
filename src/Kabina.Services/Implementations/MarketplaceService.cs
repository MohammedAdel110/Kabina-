using AutoMapper;
using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Kabina.Domain.Exceptions;

namespace Kabina.Services.Implementations;

public class MarketplaceService : IMarketplaceService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public MarketplaceService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PickupRequestDto> CreatePickupRequestAsync(Guid householdUserId, CreatePickupRequestDto dto, CancellationToken ct = default)
    {
        var statuses = await _uow.PickupRequestStatuses.ListAllAsync(ct);
        var pendingStatus = statuses.First(s => s.Code == "PENDING");

        var request = new PickupRequest
        {
            HouseholdUserId = householdUserId,
            AddressId = dto.AddressId,
            PickupRequestStatusId = pendingStatus.Id,
            RequestedForUtc = dto.RequestedForUtc
        };

        foreach (var item in dto.Items)
        {
            if (item.EstimatedWeightKg <= 0)
                throw new BusinessRuleViolationException("Estimated weight must be strictly positive.");

            request.Items.Add(new PickupRequestItem
            {
                WasteCategoryId = item.WasteCategoryId,
                EstimatedWeightKg = item.EstimatedWeightKg
            });
        }

        await _uow.PickupRequests.AddAsync(request, ct);
        await _uow.SaveChangesAsync(ct);

        request.PickupRequestStatus = pendingStatus; // For mapping
        return _mapper.Map<PickupRequestDto>(request);
    }

    public async Task<MaterialListingDto> CreateMaterialListingAsync(Guid collectorUserId, CreateMaterialListingDto dto, CancellationToken ct = default)
    {
        if (dto.EstimatedWeightKg <= 0)
            throw new BusinessRuleViolationException("Estimated weight must be strictly positive.");

        var statuses = await _uow.ListingStatuses.ListAllAsync(ct);
        var availableStatus = statuses.First(s => s.Code == "AVAILABLE");

        var listing = new MaterialListing
        {
            CollectorUserId = collectorUserId,
            WasteCategoryId = dto.WasteCategoryId,
            EstimatedWeightKg = dto.EstimatedWeightKg,
            AskingPrice = dto.AskingPrice,
            PhotoUrl = dto.PhotoUrl,
            ListingStatusId = availableStatus.Id
        };

        await _uow.MaterialListings.AddAsync(listing, ct);
        await _uow.SaveChangesAsync(ct);

        listing.ListingStatus = availableStatus;
        return _mapper.Map<MaterialListingDto>(listing);
    }

    public async Task<PickupRequestDto> ClaimPickupRequestAsync(Guid pickupRequestId, Guid collectorId, ClaimPickupRequestDto dto, CancellationToken ct = default)
    {
        var request = await _uow.PickupRequests.GetByIdAsync(pickupRequestId, ct)
            ?? throw new NotFoundException(nameof(PickupRequest), pickupRequestId);

        var statuses = await _uow.PickupRequestStatuses.ListAllAsync(ct);
        var pendingStatus = statuses.First(s => s.Code == "PENDING");
        var scheduledStatus = statuses.First(s => s.Code == "SCHEDULED");

        if (request.PickupRequestStatusId != pendingStatus.Id)
            throw new BusinessRuleViolationException("Only pending pickup requests can be claimed.");

        var jobStatuses = await _uow.JobStatuses.ListAllAsync(ct);
        var jobScheduledStatus = jobStatuses.First(s => s.Code == "SCHEDULED");

        request.PickupRequestStatusId = scheduledStatus.Id;
        request.PickupRequestStatus = scheduledStatus;

        var job = new Job
        {
            PickupRequestId = request.Id,
            CollectorUserId = collectorId,
            JobStatusId = jobScheduledStatus.Id,
            AcceptedAtUtc = dto.ProposedScheduleUtc ?? request.RequestedForUtc
        };

        await _uow.Jobs.AddAsync(job, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<PickupRequestDto>(request);
    }

    public async Task PlaceBidAsync(Guid listingId, Guid buyerId, PlaceBidDto dto, CancellationToken ct = default)
    {
        var listing = await _uow.MaterialListings.GetByIdAsync(listingId, ct)
            ?? throw new NotFoundException(nameof(MaterialListing), listingId);

        var statuses = await _uow.ListingStatuses.ListAllAsync(ct);
        var availableStatus = statuses.First(s => s.Code == "AVAILABLE");

        if (listing.ListingStatusId != availableStatus.Id)
            throw new BusinessRuleViolationException("Bids can only be placed on available listings.");

        var bidStatuses = await _uow.BidStatuses.ListAllAsync(ct);
        var pendingBidStatus = bidStatuses.First(s => s.Code == "PENDING");

        var bid = new Bid
        {
            MaterialListingId = listingId,
            BuyerUserId = buyerId,
            OfferedPrice = dto.BidAmount,
            BidStatusId = pendingBidStatus.Id
        };

        await _uow.Bids.AddAsync(bid, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<Kabina.Shared.Utilities.PagedResult<PickupRequestDto>> GetPendingPickupRequestsAsync(Kabina.Shared.Utilities.PaginationFilter filter, CancellationToken ct = default)
    {
        var statuses = await _uow.PickupRequestStatuses.ListAllAsync(ct);
        var pendingStatus = statuses.First(s => s.Code == "PENDING");

        var allRequests = await _uow.PickupRequests.ListAllAsync(ct);
        var pendingRequests = allRequests.Where(r => r.PickupRequestStatusId == pendingStatus.Id).ToList();

        var paginatedData = pendingRequests
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var mappedData = _mapper.Map<IReadOnlyList<PickupRequestDto>>(paginatedData);

        return new Kabina.Shared.Utilities.PagedResult<PickupRequestDto>(mappedData, pendingRequests.Count, filter.PageNumber, filter.PageSize);
    }

    public async Task<Kabina.Shared.Utilities.PagedResult<MaterialListingDto>> GetAvailableListingsAsync(int? wasteCategoryId, Kabina.Shared.Utilities.PaginationFilter filter, CancellationToken ct = default)
    {
        var statuses = await _uow.ListingStatuses.ListAllAsync(ct);
        var availableStatus = statuses.First(s => s.Code == "AVAILABLE");

        var allListings = await _uow.MaterialListings.ListAllAsync(ct);
        var query = allListings.Where(l => l.ListingStatusId == availableStatus.Id);

        if (wasteCategoryId.HasValue)
        {
            query = query.Where(l => l.WasteCategoryId == wasteCategoryId.Value);
        }

        var availableListings = query.ToList();

        var paginatedData = availableListings
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var mappedData = _mapper.Map<IReadOnlyList<MaterialListingDto>>(paginatedData);
        return new Kabina.Shared.Utilities.PagedResult<MaterialListingDto>(mappedData, availableListings.Count, filter.PageNumber, filter.PageSize);
    }

    public async Task CompleteJobAsync(Guid jobId, CompleteJobDto dto, CancellationToken ct = default)
    {
        var job = await _uow.Jobs.GetByIdAsync(jobId, ct)
            ?? throw new NotFoundException(nameof(Job), jobId);

        var request = await _uow.PickupRequests.GetByIdAsync(job.PickupRequestId, ct)
            ?? throw new NotFoundException(nameof(PickupRequest), job.PickupRequestId);

        var jobStatuses = await _uow.JobStatuses.ListAllAsync(ct);
        var completedJobStatus = jobStatuses.First(s => s.Code == "COMPLETED");

        var requestStatuses = await _uow.PickupRequestStatuses.ListAllAsync(ct);
        var completedRequestStatus = requestStatuses.First(s => s.Code == "COMPLETED");

        job.JobStatusId = completedJobStatus.Id;
        job.CompletedAtUtc = DateTime.UtcNow;
        job.ActualWeightKg = dto.ActualWeightKg;

        request.PickupRequestStatusId = completedRequestStatus.Id;

        await _uow.SaveChangesAsync(ct);
    }

    public async Task AcceptBidAsync(Guid listingId, Guid bidId, Guid collectorId, CancellationToken ct = default)
    {
        var listing = await _uow.MaterialListings.GetByIdAsync(listingId, ct)
            ?? throw new NotFoundException(nameof(MaterialListing), listingId);

        if (listing.CollectorUserId != collectorId)
            throw new BusinessRuleViolationException("You can only accept bids on your own listings.");

        var bid = await _uow.Bids.GetByIdAsync(bidId, ct)
            ?? throw new NotFoundException(nameof(Bid), bidId);

        if (bid.MaterialListingId != listingId)
            throw new BusinessRuleViolationException("This bid does not belong to the specified listing.");

        var listingStatuses = await _uow.ListingStatuses.ListAllAsync(ct);
        var soldStatus = listingStatuses.First(s => s.Code == "SOLD");
        listing.ListingStatusId = soldStatus.Id;

        var bidStatuses = await _uow.BidStatuses.ListAllAsync(ct);
        var acceptedBidStatus = bidStatuses.First(s => s.Code == "ACCEPTED");
        var rejectedBidStatus = bidStatuses.First(s => s.Code == "REJECTED");

        // Mark the winning bid
        bid.BidStatusId = acceptedBidStatus.Id;

        // Mark other bids as rejected
        var allBids = await _uow.Bids.ListAllAsync(ct);
        var otherBids = allBids.Where(b => b.MaterialListingId == listingId && b.Id != bidId);
        foreach (var otherBid in otherBids)
        {
            otherBid.BidStatusId = rejectedBidStatus.Id;
        }

        var paymentStatuses = await _uow.PaymentStatuses.ListAllAsync(ct);
        var pendingPaymentStatus = paymentStatuses.First(s => s.Code == "PENDING");

        var transaction = new Transaction
        {
            MaterialListingId = listingId,
            CollectorUserId = collectorId,
            BuyerUserId = bid.BuyerUserId,
            FinalPrice = bid.OfferedPrice,
            PaymentStatusId = pendingPaymentStatus.Id,
            TransactionDateUtc = DateTime.UtcNow
        };

        await _uow.Transactions.AddAsync(transaction, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task LeaveRatingAsync(Guid jobId, Guid householdId, LeaveRatingDto dto, CancellationToken ct = default)
    {
        var job = await _uow.Jobs.GetByIdAsync(jobId, ct)
            ?? throw new NotFoundException(nameof(Job), jobId);

        var request = await _uow.PickupRequests.GetByIdAsync(job.PickupRequestId, ct)
            ?? throw new NotFoundException(nameof(PickupRequest), job.PickupRequestId);

        if (request.HouseholdUserId != householdId)
            throw new BusinessRuleViolationException("You can only rate jobs you requested.");

        var jobStatuses = await _uow.JobStatuses.ListAllAsync(ct);
        var completedStatus = jobStatuses.First(s => s.Code == "COMPLETED");

        if (job.JobStatusId != completedStatus.Id)
            throw new BusinessRuleViolationException("You can only rate completed jobs.");

        var rating = new Rating
        {
            JobId = jobId,
            HouseholdUserId = householdId,
            CollectorUserId = job.CollectorUserId,
            Score = (byte)dto.Score,
            Comment = dto.Comments,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _uow.Ratings.AddAsync(rating, ct);
        await _uow.SaveChangesAsync(ct);
    }
}
