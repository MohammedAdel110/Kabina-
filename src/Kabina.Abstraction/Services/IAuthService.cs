using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
}
