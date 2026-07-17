using AutoMapper;
using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Kabina.Domain.Contracts;
using Kabina.Domain.Entities;
using Kabina.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Kabina.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto, CancellationToken ct = default)
    {
        // Rule: National ID 14 digits
        if (!Regex.IsMatch(dto.NationalId, @"^\d{14}$"))
            throw new BusinessRuleViolationException("National ID must be exactly 14 digits.");

        var existingByEmail = await _uow.Users.GetByEmailAsync(dto.Email, ct);
        if (existingByEmail != null)
            throw new BusinessRuleViolationException("Email is already registered.");

        var existingByNationalId = await _uow.Users.GetByNationalIdAsync(dto.NationalId, ct);
        if (existingByNationalId != null)
            throw new BusinessRuleViolationException("National ID is already registered.");

        var types = await _uow.UserTypes.ListAllAsync(ct);
        var type = types.FirstOrDefault(t => t.Code == dto.UserTypeCode) 
            ?? throw new NotFoundException(nameof(UserType), dto.UserTypeCode);

        var user = _mapper.Map<User>(dto);
        user.UserTypeId = type.Id;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        user.UserType = type; // For mapping
        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserPhoneNumberDto> AddPhoneNumberAsync(Guid userId, AddPhoneNumberDto dto, CancellationToken ct = default)
    {
        // Rule: Egyptian Mobile Format
        if (!Regex.IsMatch(dto.PhoneNumber, @"^01[0125]\d{8}$"))
            throw new BusinessRuleViolationException("Invalid Egyptian mobile number format.");

        var user = await _uow.Users.GetByIdAsync(userId, ct) 
            ?? throw new NotFoundException(nameof(User), userId);

        // We need the user's existing phone numbers to enforce max 2
        // Since generic repo doesn't load them eagerly by default, we just query the phone numbers repo directly
        var allPhones = await _uow.UserPhoneNumbers.ListAllAsync(ct);
        var userPhones = allPhones.Where(p => p.UserId == userId).ToList();

        // Second line of defense: Max 2 phone numbers
        if (userPhones.Count >= 2)
            throw new BusinessRuleViolationException("A user can have a maximum of 2 phone numbers.");

        byte newSlot = userPhones.Any(p => p.SlotNumber == 1) ? (byte)2 : (byte)1;

        var phone = new UserPhoneNumber
        {
            UserId = userId,
            PhoneNumber = dto.PhoneNumber,
            SlotNumber = newSlot,
            IsVerified = false
        };

        await _uow.UserPhoneNumbers.AddAsync(phone, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<UserPhoneNumberDto>(phone);
    }
}
