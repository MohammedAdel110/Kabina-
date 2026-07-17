using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class JobStatusConfiguration : IEntityTypeConfiguration<JobStatus>
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<JobStatus> builder)
    {
        builder.ToTable("JobStatuses", schema: "Marketplace");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("JobStatusId");

        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
            new JobStatus { Id = 1, Code = "ASSIGNED", CreatedAtUtc = SeedDate },
            new JobStatus { Id = 2, Code = "IN_PROGRESS", CreatedAtUtc = SeedDate },
            new JobStatus { Id = 3, Code = "COMPLETED", CreatedAtUtc = SeedDate },
            new JobStatus { Id = 4, Code = "CANCELLED", CreatedAtUtc = SeedDate }
        );
    }
}
