namespace Kabina.Abstraction.DTOs;

public record LoginDto(string Email, string Password);
public record AuthResponseDto(string Token, UserDto User);
