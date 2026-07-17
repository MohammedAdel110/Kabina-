using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class PickupRequestItem : IAuditable
{
    public Guid Id { get; set; }
    public Guid PickupRequestId { get; set; }
    public int WasteCategoryId { get; set; }
    public decimal? EstimatedWeightKg { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public PickupRequest PickupRequest { get; set; } = null!;
    public WasteCategory WasteCategory { get; set; } = null!;
}
