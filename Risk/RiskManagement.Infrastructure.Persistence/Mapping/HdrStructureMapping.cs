using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.HdrStructureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class HdrStructureMapping : IEntityTypeConfiguration<HdrStructure>
{
    public void Configure(EntityTypeBuilder<HdrStructure> b)
    {
        b.ToTable("HdrStructure");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("HdrStructure_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("HdrStructure_Desc").HasMaxLength(50);
        b.Property(x => x.Seprator).HasColumnName("HdrStructure_Seprator").HasMaxLength(10);
        b.Property(x => x.FileType).HasColumnName("HdrStructure_FileType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
