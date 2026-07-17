using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class PickupRequest : IAuditable
{
    public Guid Id { get; set; }
    public Guid HouseholdUserId { get; set; }
    public Guid AddressId { get; set; }
    public int PickupRequestStatusId { get; set; }
    public DateTime RequestedForUtc { get; set; }
    public bool IsRecurringWeekly { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    // Navigation
    public User HouseholdUser { get; set; } = null!;
    public Address Address { get; set; } = null!;
    public PickupRequestStatus PickupRequestStatus { get; set; } = null!;
    public ICollection<PickupRequestItem> Items { get; set; } = new List<PickupRequestItem>();
    public Job? Job { get; set; }
}
