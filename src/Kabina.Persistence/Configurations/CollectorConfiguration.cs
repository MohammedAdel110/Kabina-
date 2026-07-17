using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class CollectorConfiguration : IEntityTypeConfiguration<Collector>
{
    public void Configure(EntityTypeBuilder<Collector> builder)
    {
        builder.ToTable("Collectors", schema: "Ops");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.TruckNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.TruckNumber).IsUnique();

        builder.Property(x => x.LicenseNumber).HasMaxLength(30);
        builder.HasIndex(x => x.LicenseNumber).IsUnique().HasFilter("[LicenseNumber] IS NOT NULL");

        builder.Property(x => x.VehicleType).HasMaxLength(50);
        builder.Property(x => x.IsVerified).HasDefaultValue(false);

        // Relationship to Cooperative
        builder.HasOne(x => x.Cooperative)
            .WithMany(co => co.Collectors)
            .HasForeignKey(x => x.CooperativeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
