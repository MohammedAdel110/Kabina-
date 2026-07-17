namespace Kabina.Abstraction.DTOs;

public record UserDto(Guid Id, string FullName, string Email, string NationalId, bool IsActive, string UserTypeCode);
public record CreateUserDto(string FullName, string Email, string NationalId, string Password, string UserTypeCode);
public record UserPhoneNumberDto(Guid Id, string PhoneNumber, byte SlotNumber, bool IsVerified);
public record AddPhoneNumberDto(string PhoneNumber);
