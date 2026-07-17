using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class UserType : IAuditable
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string NameEn { get; set; }
    public required string NameAr { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation
    public ICollection<User> Users { get; set; } = new List<User>();
}
