using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface IHouseholdService
{
    Task<HouseholdImpactDto> GetHouseholdImpactAsync(Guid householdId, CancellationToken ct = default);
}
