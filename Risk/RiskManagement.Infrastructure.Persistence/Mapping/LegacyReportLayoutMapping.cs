using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacyReportLayoutAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacyReportLayoutMapping : IEntityTypeConfiguration<LegacyReportLayout>
{
    public void Configure(EntityTypeBuilder<LegacyReportLayout> b)
    {
        b.ToTable("System25", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("System25_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.SystemId).HasColumnName("SystemId").HasDefaultValue((int)0);
        b.Property(x => x.IdReport).HasColumnName("IdReport").HasDefaultValue((int)0);
        b.Property(x => x.StrReport).HasColumnName("StrReport").HasMaxLength(100);
        b.Property(x => x.RadifReport).HasColumnName("RadifReport").HasDefaultValue((int)0);
    }
}
