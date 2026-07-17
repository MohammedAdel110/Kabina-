using Kabina.Domain.Entities;

namespace Kabina.Domain.Contracts;

public interface ICollectorRepository : IGenericRepository<Collector>
{
    Task<Collector?> GetByTruckNumberAsync(string truckNumber, CancellationToken ct = default);
}
