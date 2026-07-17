using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class MaterialListing : IAuditable
{
    public Guid Id { get; set; }
    public Guid CollectorUserId { get; set; }
    public int WasteCategoryId { get; set; }
    public decimal EstimatedWeightKg { get; set; }
    public string? PhotoUrl { get; set; }
    public decimal? AskingPrice { get; set; }
    public int ListingStatusId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    // Navigation
    public Collector Collector { get; set; } = null!;
    public WasteCategory WasteCategory { get; set; } = null!;
    public ListingStatus ListingStatus { get; set; } = null!;
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public Transaction? Transaction { get; set; }
}
