using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskControlAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskControlMapping : IEntityTypeConfiguration<RiskControl>
{
    public void Configure(EntityTypeBuilder<RiskControl> b)
    {
        b.ToTable("RiskControl");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskControl_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PType).HasColumnName("RiskControl_pType");
        b.Property(x => x.Comment).HasColumnName("RiskControl_Comment");
        b.Property(x => x.TblMasterFkey).HasColumnName("TblMaster_Fkey");
        b.Property(x => x.RiskAnalizeFkey).HasColumnName("RiskAnalize_Fkey");
        b.Property(x => x.RiskMainFkey).HasColumnName("RiskMain_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskAnalysisAgg.RiskAnalysis>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskAnalizeFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskMainAgg.RiskMain>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskMainFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
