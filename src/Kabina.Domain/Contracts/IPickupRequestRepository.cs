using Kabina.Domain.Entities;

namespace Kabina.Domain.Contracts;

public interface IPickupRequestRepository : IGenericRepository<PickupRequest>
{
    Task<IReadOnlyList<PickupRequest>> GetPendingByHouseholdAsync(Guid householdUserId, CancellationToken ct = default);
}
