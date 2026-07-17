using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class PickupRequestStatusConfiguration : IEntityTypeConfiguration<PickupRequestStatus>
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<PickupRequestStatus> builder)
    {
        builder.ToTable("PickupRequestStatuses", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("PickupRequestStatusId");

        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
            new PickupRequestStatus { Id = 1, Code = "PENDING", CreatedAtUtc = SeedDate },
            new PickupRequestStatus { Id = 2, Code = "ACCEPTED", CreatedAtUtc = SeedDate },
            new PickupRequestStatus { Id = 3, Code = "COMPLETED", CreatedAtUtc = SeedDate },
            new PickupRequestStatus { Id = 4, Code = "CANCELLED", CreatedAtUtc = SeedDate }
        );
    }
}
