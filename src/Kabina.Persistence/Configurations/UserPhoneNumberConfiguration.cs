using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class UserPhoneNumberConfiguration : IEntityTypeConfiguration<UserPhoneNumber>
{
    public void Configure(EntityTypeBuilder<UserPhoneNumber> builder)
    {
        builder.ToTable("UserPhoneNumbers", schema: "Accounts", t =>
        {
            t.HasCheckConstraint("CK_UserPhoneNumber_SlotNumber", "[SlotNumber] IN (1, 2)");
            t.HasCheckConstraint("CK_UserPhoneNumber_EgyptianMobile", "[PhoneNumber] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("UserPhoneNumberId");

        builder.Property(x => x.PhoneNumber).HasMaxLength(11).IsFixedLength().IsRequired();
        builder.Property(x => x.IsVerified).HasDefaultValue(false);

        // Unique phone number across entire table
        builder.HasIndex(x => x.PhoneNumber).IsUnique();

        // Composite unique index: max 2 phones per user (slot 1 or 2)
        builder.HasIndex(x => new { x.UserId, x.SlotNumber }).IsUnique();

        // CHECK constraints are configured in ToTable

        // Relationship
        builder.HasOne(x => x.User)
            .WithMany(u => u.PhoneNumbers)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
