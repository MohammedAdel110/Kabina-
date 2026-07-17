using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class CooperativeConfiguration : IEntityTypeConfiguration<Cooperative>
{
    public void Configure(EntityTypeBuilder<Cooperative> builder)
    {
        builder.ToTable("Cooperatives", schema: "Ops");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("CooperativeId");

        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.RegistrationNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.RegistrationNumber).IsUnique();
        builder.Property(x => x.Governorate).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ContactPhoneNumber).HasMaxLength(20);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
    }
}
