using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Kabina.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Kabina.Persistence.Repositories;

public class CollectorRepository : GenericRepository<Collector>, ICollectorRepository
{
    public CollectorRepository(KabinaDbContext context) : base(context) { }

    public async Task<Collector?> GetByTruckNumberAsync(string truckNumber, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(c => c.TruckNumber == truckNumber, ct);
}
