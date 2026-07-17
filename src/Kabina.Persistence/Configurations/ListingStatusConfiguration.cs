using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class ListingStatusConfiguration : IEntityTypeConfiguration<ListingStatus>
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<ListingStatus> builder)
    {
        builder.ToTable("ListingStatuses", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ListingStatusId");

        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
            new ListingStatus { Id = 1, Code = "AVAILABLE", CreatedAtUtc = SeedDate },
            new ListingStatus { Id = 2, Code = "RESERVED", CreatedAtUtc = SeedDate },
            new ListingStatus { Id = 3, Code = "SOLD", CreatedAtUtc = SeedDate },
            new ListingStatus { Id = 4, Code = "WITHDRAWN", CreatedAtUtc = SeedDate }
        );
    }
}
