using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Kabina.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Kabina.Persistence.Repositories;

public class MaterialListingRepository : GenericRepository<MaterialListing>, IMaterialListingRepository
{
    public MaterialListingRepository(KabinaDbContext context) : base(context) { }

    public async Task<IReadOnlyList<MaterialListing>> GetAvailableByCategoryAsync(int wasteCategoryId, CancellationToken ct = default)
        => await _dbSet
            .Where(ml => ml.WasteCategoryId == wasteCategoryId
                      && ml.ListingStatus.Code == "AVAILABLE")
            .ToListAsync(ct);
}
