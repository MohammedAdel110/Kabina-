using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Address : IAuditable
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string Governorate { get; set; }
    public required string City { get; set; }
    public string? District { get; set; }
    public required string StreetAddress { get; set; }
    public string? Landmark { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<PickupRequest> PickupRequests { get; set; } = new List<PickupRequest>();
}
