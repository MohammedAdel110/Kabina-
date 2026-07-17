using Kabina.Domain.Contracts;

namespace Kabina.Domain.Entities;

public class User : IAuditable
{
    public Guid Id { get; set; }
    public int UserTypeId { get; set; }
    public required string FullName { get; set; }
    public required string NationalId { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public bool IsEmailVerified { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    // Navigation
    public UserType UserType { get; set; } = null!;
    public ICollection<UserPhoneNumber> PhoneNumbers { get; set; } = new List<UserPhoneNumber>();
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public Collector? Collector { get; set; }
    public Buyer? Buyer { get; set; }
}
