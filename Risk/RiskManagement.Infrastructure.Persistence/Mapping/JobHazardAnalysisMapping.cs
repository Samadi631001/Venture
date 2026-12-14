using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardAnalysisAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class JobHazardAnalysisMapping : IEntityTypeConfiguration<JobHazardAnalysis>
{
    public void Configure(EntityTypeBuilder<JobHazardAnalysis> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.JobHazard)
            .WithMany(x => x.JobHazardAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.VentureProbability)
            .WithMany(x => x.JobHazardAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureProbabilityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Intensity)
            .WithMany(x => x.JobHazardAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.IntensityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.JobHazardPeriod)
            .WithMany(x => x.JobHazardAnalyses)
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
