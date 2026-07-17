using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Job : IAuditable
{
    public Guid Id { get; set; }
    public Guid PickupRequestId { get; set; }
    public Guid CollectorUserId { get; set; }
    public int JobStatusId { get; set; }
    public DateTime? AcceptedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public decimal? ActualWeightKg { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    // Navigation
    public PickupRequest PickupRequest { get; set; } = null!;
    public Collector Collector { get; set; } = null!;
    public JobStatus JobStatus { get; set; } = null!;
    public Rating? Rating { get; set; }
}
