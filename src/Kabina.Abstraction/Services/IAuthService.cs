using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> RegisterHouseholdAsync(RegisterHouseholdDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> RegisterCollectorAsync(RegisterCollectorDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> RegisterBuyerAsync(RegisterBuyerDto dto, CancellationToken ct = default);
}
