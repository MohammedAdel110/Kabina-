using Kabina.Domain.Entities;

namespace Kabina.Domain.Contracts;

public interface IMaterialListingRepository : IGenericRepository<MaterialListing>
{
    Task<IReadOnlyList<MaterialListing>> GetAvailableByCategoryAsync(int wasteCategoryId, CancellationToken ct = default);
}
