using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureAnalysisAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureAnalysisMapping : IEntityTypeConfiguration<VentureAnalysis>
{
    public void Configure(EntityTypeBuilder<VentureAnalysis> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.Venture)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.VentureProbability)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureProbabilityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Intensity)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.IntensityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Compatibility)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.CompatibilityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Complexity)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ComplexityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Urgency)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.UrgencyId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Duration)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.DurationId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Impact)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ImpactId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.VenturePeriod)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.VenturePeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessStep)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessPeriod)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ImpactScope)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.ImpactScopeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.DominoEffect)
            .WithMany(x => x.VentureAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.DominoEffectId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
