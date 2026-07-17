using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class UserPhoneNumber : IAuditable
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public byte SlotNumber { get; set; }
    public required string PhoneNumber { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
