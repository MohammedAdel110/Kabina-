using Kabina.Abstraction.DTOs;
using Kabina.Shared.Utilities;

namespace Kabina.Abstraction.Services;

public interface IMarketplaceService
{
    Task<PickupRequestDto> CreatePickupRequestAsync(Guid householdUserId, CreatePickupRequestDto dto, CancellationToken ct = default);
    Task<MaterialListingDto> CreateMaterialListingAsync(Guid collectorUserId, CreateMaterialListingDto dto, CancellationToken ct = default);
    
    Task<PickupRequestDto> ClaimPickupRequestAsync(Guid pickupRequestId, Guid collectorId, ClaimPickupRequestDto dto, CancellationToken ct = default);
    Task PlaceBidAsync(Guid listingId, Guid buyerId, PlaceBidDto dto, CancellationToken ct = default);
    Task<PagedResult<PickupRequestDto>> GetPendingPickupRequestsAsync(PaginationFilter filter, CancellationToken ct = default);
    Task<PagedResult<MaterialListingDto>> GetAvailableListingsAsync(int? wasteCategoryId, PaginationFilter filter, CancellationToken ct = default);

    Task CompleteJobAsync(Guid jobId, CompleteJobDto dto, CancellationToken ct = default);
    Task AcceptBidAsync(Guid listingId, Guid bidId, Guid collectorId, CancellationToken ct = default);
    Task LeaveRatingAsync(Guid jobId, Guid householdId, LeaveRatingDto dto, CancellationToken ct = default);
}
