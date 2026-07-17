using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Buyer : IAuditable
{
    public Guid UserId { get; set; }
    public required string CompanyName { get; set; }
    public required string CommercialRegistrationNumber { get; set; }
    public required string TaxId { get; set; }
    public required string BuyerType { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
