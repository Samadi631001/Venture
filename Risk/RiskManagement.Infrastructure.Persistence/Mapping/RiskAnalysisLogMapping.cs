using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskAnalysisLogAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskAnalysisLogMapping : IEntityTypeConfiguration<RiskAnalysisLog>
{
    public void Configure(EntityTypeBuilder<RiskAnalysisLog> b)
    {
        b.ToTable("RiskAnalizeLog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskAnalizeLog_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Date).HasColumnName("RiskAnalizeLog_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.RiskAnalizeFkey).HasColumnName("RiskAnalize_Fkey");
        b.Property(x => x.RiskMainFkey).HasColumnName("RiskMain_Fkey");
        b.Property(x => x.RiskAnalizeBeforeDate).HasColumnName("RiskAnalize_BeforeDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ConsequenceBeforeFkey).HasColumnName("Consequence_BeforeFkey");
        b.Property(x => x.ProbabilityBeforeFkey).HasColumnName("Probability_BeforeFkey");
        b.Property(x => x.ApproachBeforeListFkey).HasColumnName("Approach_BeforeListFkey").IsUnicode(false).HasMaxLength(100);
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.ProcessDorehHdrFkey).HasColumnName("ProcessDorehHdr_Fkey");
        b.Property(x => x.RiskAnalizeAfterDate).HasColumnName("RiskAnalize_AfterDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ConsequenceAfterFkey).HasColumnName("Consequence_AfterFkey");
        b.Property(x => x.ApproachAfterListFkey).HasColumnName("Approach_AfterListFkey").IsUnicode(false).HasMaxLength(100);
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
        b.HasOne<global::RiskManagement.Domain.ConsequenceAgg.Consequence>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceBeforeFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ProbabilityAgg.Probability>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityBeforeFkey })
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
        b.HasOne<global::RiskManagement.Domain.ConsequenceAgg.Consequence>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceAfterFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
