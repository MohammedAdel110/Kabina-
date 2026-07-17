namespace Kabina.Abstraction.DTOs;

public record LoginDto(string Email, string Password);
public record AuthResponseDto(string Token, UserDto User);

public record RegisterHouseholdDto(string FullName, string NationalId, string Email, string Password);

public record RegisterCollectorDto(string FullName, string NationalId, string Email, string Password, string TruckNumber, string? LicenseNumber, string? VehicleType, Guid? CooperativeId);

public record RegisterBuyerDto(string FullName, string NationalId, string Email, string Password, string CompanyName, string CommercialRegistrationNumber, string TaxId, string BuyerType);
