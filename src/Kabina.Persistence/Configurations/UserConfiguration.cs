using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", schema: "Accounts", t => t.HasCheckConstraint("CK_User_NationalId_DigitsOnly", "[NationalId] LIKE REPLICATE('[0-9]', 14)"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("UserId");

        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.NationalId).HasMaxLength(14).IsFixedLength().IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
        builder.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();

        builder.Property(x => x.IsEmailVerified).HasDefaultValue(false);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);

        builder.Property(x => x.RowVersion).IsRowVersion();

        // Filtered unique indexes (only non-deleted users)
        builder.HasIndex(x => x.NationalId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // CHECK constraints are configured in ToTable

        // Relationships
        builder.HasOne(x => x.UserType)
            .WithMany(ut => ut.Users)
            .HasForeignKey(x => x.UserTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Collector)
            .WithOne(c => c.User)
            .HasForeignKey<Collector>(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Buyer)
            .WithOne(b => b.User)
            .HasForeignKey<Buyer>(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
