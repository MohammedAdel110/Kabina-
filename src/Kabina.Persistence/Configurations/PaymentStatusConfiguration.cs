using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class PaymentStatusConfiguration : IEntityTypeConfiguration<PaymentStatus>
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<PaymentStatus> builder)
    {
        builder.ToTable("PaymentStatuses", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("PaymentStatusId");

        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
            new PaymentStatus { Id = 1, Code = "UNPAID", CreatedAtUtc = SeedDate },
            new PaymentStatus { Id = 2, Code = "PAID", CreatedAtUtc = SeedDate },
            new PaymentStatus { Id = 3, Code = "DISPUTED", CreatedAtUtc = SeedDate },
            new PaymentStatus { Id = 4, Code = "REFUNDED", CreatedAtUtc = SeedDate }
        );
    }
}
