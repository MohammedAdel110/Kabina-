using Kabina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kabina.Persistence.Configurations;

public class UserTypeConfiguration : IEntityTypeConfiguration<UserType>
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<UserType> builder)
    {
        builder.ToTable("UserTypes", schema: "Accounts");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("UserTypeId");

        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.Property(x => x.NameEn).HasMaxLength(50).IsRequired();
        builder.Property(x => x.NameAr).HasMaxLength(50).IsRequired();

        builder.HasData(
            new UserType { Id = 1, Code = "HOUSEHOLD", NameEn = "Household", NameAr = "أسرة", CreatedAtUtc = SeedDate },
            new UserType { Id = 2, Code = "COLLECTOR", NameEn = "Collector", NameAr = "جامع قمامة", CreatedAtUtc = SeedDate },
            new UserType { Id = 3, Code = "BUYER", NameEn = "Buyer", NameAr = "مشترٍ", CreatedAtUtc = SeedDate },
            new UserType { Id = 4, Code = "ADMIN", NameEn = "Admin", NameAr = "مسؤول النظام", CreatedAtUtc = SeedDate }
        );
    }
}
