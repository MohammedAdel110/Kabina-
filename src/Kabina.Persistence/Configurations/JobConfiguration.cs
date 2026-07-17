using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Jobs", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("JobId");

        builder.Property(x => x.ActualWeightKg).HasPrecision(8, 2);
        builder.Property(x => x.RowVersion).IsRowVersion();

        // Unique: one job per pickup request
        builder.HasIndex(x => x.PickupRequestId).IsUnique();

        // Relationships
        builder.HasOne(x => x.PickupRequest)
            .WithOne(pr => pr.Job)
            .HasForeignKey<Job>(x => x.PickupRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Collector)
            .WithMany(c => c.Jobs)
            .HasForeignKey(x => x.CollectorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.JobStatus)
            .WithMany()
            .HasForeignKey(x => x.JobStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
