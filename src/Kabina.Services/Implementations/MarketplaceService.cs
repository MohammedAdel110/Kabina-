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
}
