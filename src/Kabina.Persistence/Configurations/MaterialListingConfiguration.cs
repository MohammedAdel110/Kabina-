using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class MaterialListingConfiguration : IEntityTypeConfiguration<MaterialListing>
{
    public void Configure(EntityTypeBuilder<MaterialListing> builder)
    {
        builder.ToTable("MaterialListings", schema: "Marketplace", t => t.HasCheckConstraint("CK_MaterialListing_WeightPositive", "[EstimatedWeightKg] > 0"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("MaterialListingId");

        builder.Property(x => x.EstimatedWeightKg).HasPrecision(8, 2);
        builder.Property(x => x.PhotoUrl).HasMaxLength(500);
        builder.Property(x => x.AskingPrice).HasPrecision(10, 2);
        builder.Property(x => x.RowVersion).IsRowVersion();

        // CHECK constraints are configured in ToTable

        // Relationships
        builder.HasOne(x => x.Collector)
            .WithMany(c => c.MaterialListings)
            .HasForeignKey(x => x.CollectorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.WasteCategory)
            .WithMany()
            .HasForeignKey(x => x.WasteCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ListingStatus)
            .WithMany()
            .HasForeignKey(x => x.ListingStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
