using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions", schema: "Marketplace", t => t.HasCheckConstraint("CK_Transaction_PricePositive", "[FinalPrice] > 0"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("TransactionId");

        builder.Property(x => x.FinalPrice).HasPrecision(10, 2);
        builder.Property(x => x.PaymentMethod).HasMaxLength(30);

        // CHECK constraints are configured in ToTable

        // Unique: one transaction per listing
        builder.HasIndex(x => x.MaterialListingId).IsUnique();

        // Relationships
        builder.HasOne(x => x.MaterialListing)
            .WithOne(ml => ml.Transaction)
            .HasForeignKey<Transaction>(x => x.MaterialListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Buyer)
            .WithMany(b => b.Transactions)
            .HasForeignKey(x => x.BuyerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Collector)
            .WithMany(c => c.Transactions)
            .HasForeignKey(x => x.CollectorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PaymentStatus)
            .WithMany()
            .HasForeignKey(x => x.PaymentStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
