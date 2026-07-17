using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.ToTable("Ratings", schema: "Marketplace", t => t.HasCheckConstraint("CK_Rating_ScoreRange", "[Score] >= 1 AND [Score] <= 5"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("RatingId");

        builder.Property(x => x.Comment).HasMaxLength(500);

        // CHECK constraints are configured in ToTable

        // Unique: one rating per job
        builder.HasIndex(x => x.JobId).IsUnique();

        // Relationships
        builder.HasOne(x => x.Job)
            .WithOne(j => j.Rating)
            .HasForeignKey<Rating>(x => x.JobId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.HouseholdUser)
            .WithMany()
            .HasForeignKey(x => x.HouseholdUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Collector)
            .WithMany(c => c.Ratings)
            .HasForeignKey(x => x.CollectorUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
