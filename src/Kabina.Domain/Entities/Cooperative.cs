using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class Cooperative : IAuditable
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string RegistrationNumber { get; set; }
    public required string Governorate { get; set; }
    public string? ContactPhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public ICollection<Collector> Collectors { get; set; } = new List<Collector>();
}
