using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureAnalysisAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureAnalysisMapping : IEntityTypeConfiguration<VentureAnalysis>
{
    public void Configure(EntityTypeBuilder<VentureAnalysis> b)
    {
        b.ToTable("VentureAnalize");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VentureAnalize_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.VentureFkey).HasColumnName("Venture_Fkey");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.TblProbabilityFkey).HasColumnName("TblProbability_Fkey");
        b.Property(x => x.IntensityFkey).HasColumnName("Intensity_Fkey");
        b.Property(x => x.CompatibilityFkey).HasColumnName("Compatibility_Fkey");
        b.Property(x => x.ComplexityFkey).HasColumnName("Complexity_Fkey");
        b.Property(x => x.ImediacyFkey).HasColumnName("Imediacy_Fkey");
        b.Property(x => x.DuranceFkey).HasColumnName("Durance_Fkey");
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.ImpactFkey).HasColumnName("Impact_Fkey");
        b.Property(x => x.VenturePeriodFkey).HasColumnName("VenturePeriod_Fkey");
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.ProcessDorehHdrFkey).HasColumnName("ProcessDorehHdr_Fkey");
        b.Property(x => x.TypeSend).HasColumnName("TypeSend");
        b.Property(x => x.AffectDomainId).HasColumnName("AffectDomainId");
        b.Property(x => x.DominoAffectId).HasColumnName("DominoAffectId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureAgg.Venture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.VentureProbabilityAgg.VentureProbability>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.TblProbabilityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.IntensityAgg.Intensity>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.IntensityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.CompatibilityAgg.Compatibility>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.CompatibilityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ComplexityAgg.Complexity>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ComplexityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ImediacyAgg.Imediacy>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ImediacyFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.DuranceAgg.Durance>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.DuranceFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ImpactAgg.Impact>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ImpactFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.VenturePeriodAgg.VenturePeriod>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VenturePeriodFkey })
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
        b.HasOne<global::RiskManagement.Domain.AffectDomainAgg.AffectDomain>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.AffectDomainId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.DominoAffectAgg.DominoAffect>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.DominoAffectId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
