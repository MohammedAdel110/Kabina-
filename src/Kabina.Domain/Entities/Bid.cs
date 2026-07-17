using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Bid : IAuditable
{
    public Guid Id { get; set; }
    public Guid MaterialListingId { get; set; }
    public Guid BuyerUserId { get; set; }
    public decimal OfferedPrice { get; set; }
    public int BidStatusId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public MaterialListing MaterialListing { get; set; } = null!;
    public Buyer Buyer { get; set; } = null!;
    public BidStatus BidStatus { get; set; } = null!;
}
