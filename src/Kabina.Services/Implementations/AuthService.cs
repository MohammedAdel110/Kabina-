using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Kabina.Domain.Contracts;
using Kabina.Domain.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;

namespace Kabina.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork uow, IMapper mapper, IConfiguration configuration)
    {
        _uow = uow;
        _mapper = mapper;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByEmailAsync(dto.Email, ct) 
            ?? throw new BusinessRuleViolationException("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new BusinessRuleViolationException("Invalid email or password.");

        if (!user.IsActive || user.IsDeleted)
            throw new BusinessRuleViolationException("User account is disabled or deleted.");

        var types = await _uow.UserTypes.ListAllAsync(ct);
        var type = types.FirstOrDefault(t => t.Id == user.UserTypeId);
        var typeCode = type?.Code ?? "Unknown";

        user.UserType = type!;
        var token = GenerateToken(user, typeCode);
        return new AuthResponseDto(token, _mapper.Map<UserDto>(user));
    }

    public async Task<AuthResponseDto> RegisterHouseholdAsync(RegisterHouseholdDto dto, CancellationToken ct = default)
    {
        await ValidateNewUserAsync(dto.Email, dto.NationalId, ct);
        
        var types = await _uow.UserTypes.ListAllAsync(ct);
        var householdType = types.First(t => t.Code == "HOUSEHOLD");

        var user = new Kabina.Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            UserTypeId = householdType.Id,
            FullName = dto.FullName,
            NationalId = dto.NationalId,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            IsEmailVerified = false,
            IsActive = true
        };

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        user.UserType = householdType;
        var token = GenerateToken(user, householdType.Code);
        return new AuthResponseDto(token, _mapper.Map<UserDto>(user));
    }

    public async Task<AuthResponseDto> RegisterCollectorAsync(RegisterCollectorDto dto, CancellationToken ct = default)
    {
        await ValidateNewUserAsync(dto.Email, dto.NationalId, ct);
        
        var types = await _uow.UserTypes.ListAllAsync(ct);
        var collectorType = types.First(t => t.Code == "COLLECTOR");

        var user = new Kabina.Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            UserTypeId = collectorType.Id,
            FullName = dto.FullName,
            NationalId = dto.NationalId,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            IsEmailVerified = false,
            IsActive = true
        };

        var collector = new Kabina.Domain.Entities.Collector
        {
            UserId = user.Id,
            TruckNumber = dto.TruckNumber,
            LicenseNumber = dto.LicenseNumber,
            VehicleType = dto.VehicleType,
            CooperativeId = dto.CooperativeId,
            IsVerified = false,
            JoinedAtUtc = DateTime.UtcNow
        };

        user.Collector = collector;
        await _uow.Users.AddAsync(user, ct);
        // Note: Collector is added via navigation property
        await _uow.SaveChangesAsync(ct);

        user.UserType = collectorType;
        var token = GenerateToken(user, collectorType.Code);
        return new AuthResponseDto(token, _mapper.Map<UserDto>(user));
    }

    public async Task<AuthResponseDto> RegisterBuyerAsync(RegisterBuyerDto dto, CancellationToken ct = default)
    {
        await ValidateNewUserAsync(dto.Email, dto.NationalId, ct);
        
        var types = await _uow.UserTypes.ListAllAsync(ct);
        var buyerType = types.First(t => t.Code == "BUYER");

        var user = new Kabina.Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            UserTypeId = buyerType.Id,
            FullName = dto.FullName,
            NationalId = dto.NationalId,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            IsEmailVerified = false,
            IsActive = true
        };

        var buyer = new Kabina.Domain.Entities.Buyer
        {
            UserId = user.Id,
            CompanyName = dto.CompanyName,
            CommercialRegistrationNumber = dto.CommercialRegistrationNumber,
            TaxId = dto.TaxId,
            BuyerType = dto.BuyerType,
            IsVerified = false
        };

        user.Buyer = buyer;
        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        user.UserType = buyerType;
        var token = GenerateToken(user, buyerType.Code);
        return new AuthResponseDto(token, _mapper.Map<UserDto>(user));
    }

    private async Task ValidateNewUserAsync(string email, string nationalId, CancellationToken ct)
    {
        if (await _uow.Users.GetByEmailAsync(email, ct) != null)
            throw new BusinessRuleViolationException("Email is already registered.");
        
        if (await _uow.Users.GetByNationalIdAsync(nationalId, ct) != null)
            throw new BusinessRuleViolationException("National ID is already registered.");
    }

    private string GenerateToken(Kabina.Domain.Entities.User user, string typeCode)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"] ?? throw new InvalidOperationException("JWT Secret missing"));
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, typeCode)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
