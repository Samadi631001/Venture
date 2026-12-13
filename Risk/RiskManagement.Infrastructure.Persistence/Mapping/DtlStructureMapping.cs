using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.DtlStructureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class DtlStructureMapping : IEntityTypeConfiguration<DtlStructure>
{
    public void Configure(EntityTypeBuilder<DtlStructure> b)
    {
        b.ToTable("DtlStructure");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("DtlStructure_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.HdrStructureFkey).HasColumnName("HdrStructure_Fkey");
        b.Property(x => x.Radif).HasColumnName("DtlStructure_Radif");
        b.Property(x => x.LName).HasColumnName("DtlStructure_LName").IsUnicode(false).HasMaxLength(20);
        b.Property(x => x.FName).HasColumnName("DtlStructure_FName").HasMaxLength(50);
        b.Property(x => x.FldType).HasColumnName("DtlStructure_FldType");
        b.Property(x => x.ColNo).HasColumnName("DtlStructure_ColNo");
        b.Property(x => x.CharCount).HasColumnName("DtlStructure_CharCount");
        b.Property(x => x.StartIndex).HasColumnName("DtlStructure_StartIndex");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.HdrStructureAgg.HdrStructure>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.HdrStructureFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
