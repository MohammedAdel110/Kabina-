using FluentValidation;
using Kabina.Abstraction.DTOs;

namespace Kabina.Services.Validators;

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class RegisterHouseholdDtoValidator : AbstractValidator<RegisterHouseholdDto>
{
    public RegisterHouseholdDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NationalId).NotEmpty().Matches(@"^\d{14}$").WithMessage("National ID must be exactly 14 digits.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.").Matches(@"[0-9]").WithMessage("Password must contain at least one number.");
    }
}

public class RegisterCollectorDtoValidator : AbstractValidator<RegisterCollectorDto>
{
    public RegisterCollectorDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NationalId).NotEmpty().Matches(@"^\d{14}$").WithMessage("National ID must be exactly 14 digits.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).Matches(@"[A-Z]").Matches(@"[0-9]");
        RuleFor(x => x.TruckNumber).NotEmpty().MaximumLength(20);
    }
}

public class RegisterBuyerDtoValidator : AbstractValidator<RegisterBuyerDto>
{
    public RegisterBuyerDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NationalId).NotEmpty().Matches(@"^\d{14}$").WithMessage("National ID must be exactly 14 digits.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).Matches(@"[A-Z]").Matches(@"[0-9]");
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CommercialRegistrationNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TaxId).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BuyerType).NotEmpty().MaximumLength(50);
    }
}
