using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface IMarketplaceService
{
    Task<PickupRequestDto> CreatePickupRequestAsync(Guid householdUserId, CreatePickupRequestDto dto, CancellationToken ct = default);
    Task<MaterialListingDto> CreateMaterialListingAsync(Guid collectorUserId, CreateMaterialListingDto dto, CancellationToken ct = default);
}
