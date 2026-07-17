using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Collector : IAuditable
{
    public Guid UserId { get; set; }
    public Guid? CooperativeId { get; set; }
    public required string TruckNumber { get; set; }
    public string? LicenseNumber { get; set; }
    public string? VehicleType { get; set; }
    public DateTime JoinedAtUtc { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Cooperative? Cooperative { get; set; }
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
    public ICollection<MaterialListing> MaterialListings { get; set; } = new List<MaterialListing>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}
