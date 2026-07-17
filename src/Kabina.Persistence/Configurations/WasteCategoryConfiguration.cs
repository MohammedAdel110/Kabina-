using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class WasteCategoryConfiguration : IEntityTypeConfiguration<WasteCategory>
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<WasteCategory> builder)
    {
        builder.ToTable("WasteCategories", schema: "Ops");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("WasteCategoryId");

        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.NameEn).HasMaxLength(50).IsRequired();
        builder.Property(x => x.NameAr).HasMaxLength(50).IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);

        builder.HasData(
            new WasteCategory { Id = 1, Code = "PLASTIC", NameEn = "Plastic", NameAr = "بلاستيك", IsActive = true, CreatedAtUtc = SeedDate },
            new WasteCategory { Id = 2, Code = "PAPER", NameEn = "Paper", NameAr = "ورق", IsActive = true, CreatedAtUtc = SeedDate },
            new WasteCategory { Id = 3, Code = "METAL", NameEn = "Metal", NameAr = "معادن", IsActive = true, CreatedAtUtc = SeedDate },
            new WasteCategory { Id = 4, Code = "ORGANIC", NameEn = "Organic", NameAr = "عضوي", IsActive = true, CreatedAtUtc = SeedDate },
            new WasteCategory { Id = 5, Code = "EWASTE", NameEn = "E-Waste", NameAr = "نفايات إلكترونية", IsActive = true, CreatedAtUtc = SeedDate },
            new WasteCategory { Id = 6, Code = "OTHER", NameEn = "Other", NameAr = "أخرى", IsActive = true, CreatedAtUtc = SeedDate }
        );
    }
}
