using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class PaymentStatus : IAuditable
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
