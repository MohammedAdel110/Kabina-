using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class BidStatusConfiguration : IEntityTypeConfiguration<BidStatus>
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<BidStatus> builder)
    {
        builder.ToTable("BidStatuses", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("BidStatusId");

        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
            new BidStatus { Id = 1, Code = "PENDING", CreatedAtUtc = SeedDate },
            new BidStatus { Id = 2, Code = "ACCEPTED", CreatedAtUtc = SeedDate },
            new BidStatus { Id = 3, Code = "REJECTED", CreatedAtUtc = SeedDate },
            new BidStatus { Id = 4, Code = "WITHDRAWN", CreatedAtUtc = SeedDate }
        );
    }
}
