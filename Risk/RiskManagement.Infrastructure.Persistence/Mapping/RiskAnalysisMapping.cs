using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskAnalysisAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskAnalysisMapping : IEntityTypeConfiguration<RiskAnalysis>
{
    public void Configure(EntityTypeBuilder<RiskAnalysis> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Date).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.Number).IsUnicode(false).HasMaxLength(10);
        builder.Property(x => x.ApproachIds).IsUnicode(false).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.RiskRecord)
            .WithMany(x => x.RiskAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskRecordId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Consequence)
            .WithMany(x => x.RiskAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Probability)
            .WithMany(x => x.RiskAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessStep)
            .WithMany(x => x.RiskAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessPeriod)
            .WithMany(x => x.RiskAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
