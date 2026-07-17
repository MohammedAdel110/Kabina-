using Kabina.Domain.Entities;

namespace Kabina.Domain.Contracts;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByNationalIdAsync(string nationalId, CancellationToken ct = default);
}
