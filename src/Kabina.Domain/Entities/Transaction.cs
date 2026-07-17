using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Transaction : IAuditable
{
    public Guid Id { get; set; }
    public Guid MaterialListingId { get; set; }
    public Guid BuyerUserId { get; set; }
    public Guid CollectorUserId { get; set; }
    public decimal FinalPrice { get; set; }
    public int PaymentStatusId { get; set; }
    public string? PaymentMethod { get; set; }
    public DateTime TransactionDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public MaterialListing MaterialListing { get; set; } = null!;
    public Buyer Buyer { get; set; } = null!;
    public Collector Collector { get; set; } = null!;
    public PaymentStatus PaymentStatus { get; set; } = null!;
}
