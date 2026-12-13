using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskAnalysisAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskAnalysisMapping : IEntityTypeConfiguration<RiskAnalysis>
{
    public void Configure(EntityTypeBuilder<RiskAnalysis> b)
    {
        b.ToTable("RiskAnalize");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskAnalize_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Date).HasColumnName("RiskAnalize_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.No).HasColumnName("RiskAnalize_No").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.RiskMainFkey).HasColumnName("RiskMain_Fkey");
        b.Property(x => x.ConsequenceFkey).HasColumnName("Consequence_Fkey");
        b.Property(x => x.ProbabilityFkey).HasColumnName("Probability_Fkey");
        b.Property(x => x.ApproachListFkey).HasColumnName("Approach_ListFkey").IsUnicode(false).HasMaxLength(100);
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.ProcessDorehHdrFkey).HasColumnName("ProcessDorehHdr_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskMainAgg.RiskMain>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskMainFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ConsequenceAgg.Consequence>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ProbabilityAgg.Probability>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.FlwProcessBoxAgg.FlwProcessBox>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.FlwProcessBoxFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessDorehHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
