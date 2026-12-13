using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.GradeRiskAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class GradeRiskMapping : IEntityTypeConfiguration<GradeRisk>
{
    public void Configure(EntityTypeBuilder<GradeRisk> b)
    {
        b.ToTable("GradeRisk");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("GradeRisk_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.ProbabilityFkey).HasColumnName("Probability_Fkey");
        b.Property(x => x.ForceRiskFkey).HasColumnName("ForceRisk_Fkey");
        b.Property(x => x.ConsequenceFkey).HasColumnName("Consequence_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.ProbabilityFkey, x.ConsequenceFkey }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.ProbabilityAgg.Probability>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ForceRiskAgg.ForceRisk>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ForceRiskFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ConsequenceAgg.Consequence>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
