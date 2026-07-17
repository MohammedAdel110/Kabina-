using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Rating : IAuditable
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public Guid HouseholdUserId { get; set; }
    public Guid CollectorUserId { get; set; }
    public byte Score { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public Job Job { get; set; } = null!;
    public User HouseholdUser { get; set; } = null!;
    public Collector Collector { get; set; } = null!;
}
