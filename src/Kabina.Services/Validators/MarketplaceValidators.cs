using FluentValidation;
using Kabina.Abstraction.DTOs;

namespace Kabina.Services.Validators;

public class CreatePickupRequestDtoValidator : AbstractValidator<CreatePickupRequestDto>
{
    public CreatePickupRequestDtoValidator()
    {
        RuleFor(x => x.AddressId).NotEmpty();
        RuleFor(x => x.RequestedForUtc).GreaterThan(System.DateTime.UtcNow);
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).SetValidator(new CreatePickupRequestItemDtoValidator());
    }
}

public class CreatePickupRequestItemDtoValidator : AbstractValidator<CreatePickupRequestItemDto>
{
    public CreatePickupRequestItemDtoValidator()
    {
        RuleFor(x => x.WasteCategoryId).GreaterThan(0);
        RuleFor(x => x.EstimatedWeightKg).GreaterThan(0);
    }
}

public class CreateMaterialListingDtoValidator : AbstractValidator<CreateMaterialListingDto>
{
    public CreateMaterialListingDtoValidator()
    {
        RuleFor(x => x.WasteCategoryId).GreaterThan(0);
        RuleFor(x => x.EstimatedWeightKg).GreaterThan(0);
        RuleFor(x => x.AskingPrice).GreaterThan(0).When(x => x.AskingPrice.HasValue);
    }
}

public class PlaceBidDtoValidator : AbstractValidator<PlaceBidDto>
{
    public PlaceBidDtoValidator()
    {
        RuleFor(x => x.BidAmount).GreaterThan(0);
    }
}

public class CompleteJobDtoValidator : AbstractValidator<CompleteJobDto>
{
    public CompleteJobDtoValidator()
    {
        RuleFor(x => x.ActualWeightKg).GreaterThan(0);
    }
}

public class LeaveRatingDtoValidator : AbstractValidator<LeaveRatingDto>
{
    public LeaveRatingDtoValidator()
    {
        RuleFor(x => x.Score).InclusiveBetween(1, 5);
        RuleFor(x => x.Comments).MaximumLength(500);
    }
}
