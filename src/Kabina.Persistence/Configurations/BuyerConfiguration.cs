using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class BuyerConfiguration : IEntityTypeConfiguration<Buyer>
{
    public void Configure(EntityTypeBuilder<Buyer> builder)
    {
        builder.ToTable("Buyers", schema: "Ops");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.CompanyName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CommercialRegistrationNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.CommercialRegistrationNumber).IsUnique();
        builder.Property(x => x.TaxId).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.TaxId).IsUnique();
        builder.Property(x => x.BuyerType).HasMaxLength(50).IsRequired();
        builder.Property(x => x.IsVerified).HasDefaultValue(false);
    }
}
