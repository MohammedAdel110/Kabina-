using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Kabina.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Kabina.Persistence.Repositories;

public class PickupRequestRepository : GenericRepository<PickupRequest>, IPickupRequestRepository
{
    public PickupRequestRepository(KabinaDbContext context) : base(context) { }

    public async Task<IReadOnlyList<PickupRequest>> GetPendingByHouseholdAsync(Guid householdUserId, CancellationToken ct = default)
        => await _dbSet
            .Include(pr => pr.Items)
            .Where(pr => pr.HouseholdUserId == householdUserId
                      && pr.PickupRequestStatus.Code == "PENDING")
            .ToListAsync(ct);
}
