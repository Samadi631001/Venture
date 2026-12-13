using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardsAnalysisAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class JobHazardsAnalysisMapping : IEntityTypeConfiguration<JobHazardsAnalysis>
{
    public void Configure(EntityTypeBuilder<JobHazardsAnalysis> b)
    {
        b.ToTable("JobHazardsAnalize");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.JobHazardsHdrId).HasColumnName("JobHazardsHdrId");
        b.Property(x => x.TblProbabilityId).HasColumnName("TblProbabilityId");
        b.Property(x => x.IntensityId).HasColumnName("IntensityId");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.Creator).HasColumnName("Creator");
        b.Property(x => x.JobHazardsPeriodId).HasColumnName("JobHazardsPeriodId");
        b.Property(x => x.TypeSend).HasColumnName("TypeSend");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.JobHazardsHeaderAgg.JobHazardsHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardsHdrId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.VentureProbabilityAgg.VentureProbability>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.TblProbabilityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.IntensityAgg.Intensity>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.IntensityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.JobHazardsPeriodAgg.JobHazardsPeriod>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardsPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
