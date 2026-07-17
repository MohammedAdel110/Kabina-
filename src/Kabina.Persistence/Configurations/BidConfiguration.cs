using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class BidConfiguration : IEntityTypeConfiguration<Bid>
{
    public void Configure(EntityTypeBuilder<Bid> builder)
    {
        builder.ToTable("Bids", schema: "Marketplace", t => t.HasCheckConstraint("CK_Bid_PricePositive", "[OfferedPrice] > 0"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("BidId");

        builder.Property(x => x.OfferedPrice).HasPrecision(10, 2);

        // CHECK constraints are configured in ToTable

        // Composite unique: one bid per buyer per listing
        builder.HasIndex(x => new { x.MaterialListingId, x.BuyerUserId }).IsUnique();

        // Relationships
        builder.HasOne(x => x.MaterialListing)
            .WithMany(ml => ml.Bids)
            .HasForeignKey(x => x.MaterialListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Buyer)
            .WithMany(b => b.Bids)
            .HasForeignKey(x => x.BuyerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.BidStatus)
            .WithMany()
            .HasForeignKey(x => x.BidStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
