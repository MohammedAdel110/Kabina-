using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class PickupRequestConfiguration : IEntityTypeConfiguration<PickupRequest>
{
    public void Configure(EntityTypeBuilder<PickupRequest> builder)
    {
        builder.ToTable("PickupRequests", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("PickupRequestId");

        builder.Property(x => x.IsRecurringWeekly).HasDefaultValue(false);
        builder.Property(x => x.RowVersion).IsRowVersion();

        // Relationships
        builder.HasOne(x => x.HouseholdUser)
            .WithMany()
            .HasForeignKey(x => x.HouseholdUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Address)
            .WithMany(a => a.PickupRequests)
            .HasForeignKey(x => x.AddressId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PickupRequestStatus)
            .WithMany()
            .HasForeignKey(x => x.PickupRequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
