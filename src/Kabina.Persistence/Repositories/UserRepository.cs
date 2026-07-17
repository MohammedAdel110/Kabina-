using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Kabina.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Kabina.Persistence.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(KabinaDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted, ct);

    public async Task<User?> GetByNationalIdAsync(string nationalId, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.NationalId == nationalId && !u.IsDeleted, ct);
}
