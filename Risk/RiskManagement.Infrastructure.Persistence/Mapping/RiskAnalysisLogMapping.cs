using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskAnalysisLogAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskAnalysisLogMapping : IEntityTypeConfiguration<RiskAnalysisLog>
{
    public void Configure(EntityTypeBuilder<RiskAnalysisLog> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Date).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PreviousAnalysisDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PreviousApproachIds).IsUnicode(false).HasMaxLength(100);
        builder.Property(x => x.NewAnalysisDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.NewApproachIds).IsUnicode(false).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.RiskAnalysis)
            .WithMany(x => x.RiskAnalysisLogs)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskAnalysisId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskRecord)
            .WithMany(x => x.RiskAnalysisLogs)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskRecordId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ConsequenceBefore)
            .WithMany(x => x.RiskAnalysisLogsByConsequenceBefore)
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceBeforeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProbabilityBefore)
            .WithMany(x => x.RiskAnalysisLogs)
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityBeforeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessStep)
            .WithMany(x => x.RiskAnalysisLogs)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessPeriod)
            .WithMany(x => x.RiskAnalysisLogs)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ConsequenceAfter)
            .WithMany(x => x.RiskAnalysisLogsByConsequenceAfter)
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceAfterId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
