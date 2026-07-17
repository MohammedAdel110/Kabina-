using FluentValidation;
using Kabina.Abstraction.DTOs;

namespace Kabina.Services.Validators;

public class CreateUserDtoValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.NationalId).NotEmpty().Matches(@"^\d{14}$").WithMessage("National ID must be exactly 14 digits.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.UserTypeCode).NotEmpty();
    }
}

public class AddPhoneNumberDtoValidator : AbstractValidator<AddPhoneNumberDto>
{
    public AddPhoneNumberDtoValidator()
    {
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^01[0125]\d{8}$").WithMessage("Invalid Egyptian mobile number format.");
    }
}
