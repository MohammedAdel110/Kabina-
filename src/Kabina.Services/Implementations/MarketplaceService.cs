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
}
