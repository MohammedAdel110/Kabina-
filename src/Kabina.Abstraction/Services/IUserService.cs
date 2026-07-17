using Kabina.Abstraction.DTOs;

namespace Kabina.Abstraction.Services;

public interface IUserService
{
    Task<UserDto> CreateUserAsync(CreateUserDto dto, CancellationToken ct = default);
    Task<UserPhoneNumberDto> AddPhoneNumberAsync(Guid userId, AddPhoneNumberDto dto, CancellationToken ct = default);
}
