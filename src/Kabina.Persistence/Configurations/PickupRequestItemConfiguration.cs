using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class PickupRequestItemConfiguration : IEntityTypeConfiguration<PickupRequestItem>
{
    public void Configure(EntityTypeBuilder<PickupRequestItem> builder)
    {
        builder.ToTable("PickupRequestItems", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("PickupRequestItemId");

        builder.Property(x => x.EstimatedWeightKg).HasPrecision(8, 2);

        // Composite unique index
        builder.HasIndex(x => new { x.PickupRequestId, x.WasteCategoryId }).IsUnique();

        // Relationships
        builder.HasOne(x => x.PickupRequest)
            .WithMany(pr => pr.Items)
            .HasForeignKey(x => x.PickupRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.WasteCategory)
            .WithMany()
            .HasForeignKey(x => x.WasteCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
