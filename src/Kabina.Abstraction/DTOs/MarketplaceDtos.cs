namespace Kabina.Abstraction.DTOs;

public record PickupRequestDto(Guid Id, Guid HouseholdUserId, Guid AddressId, string StatusCode, DateTime RequestedForUtc);
public record CreatePickupRequestDto(Guid AddressId, DateTime RequestedForUtc, List<CreatePickupRequestItemDto> Items);
public record CreatePickupRequestItemDto(int WasteCategoryId, decimal EstimatedWeightKg);
public record JobDto(Guid Id, Guid PickupRequestId, Guid CollectorUserId, string StatusCode, decimal? ActualWeightKg);
public record MaterialListingDto(Guid Id, Guid CollectorUserId, int WasteCategoryId, decimal EstimatedWeightKg, decimal? AskingPrice, string StatusCode);
public record CreateMaterialListingDto(int WasteCategoryId, decimal EstimatedWeightKg, decimal? AskingPrice, string? PhotoUrl);

public record ClaimPickupRequestDto(DateTime? ProposedScheduleUtc, string? Notes);

public record PlaceBidDto(decimal BidAmount, string? Notes);

public record CompleteJobDto(decimal ActualWeightKg);

public record LeaveRatingDto(int Score, string? Comments);

