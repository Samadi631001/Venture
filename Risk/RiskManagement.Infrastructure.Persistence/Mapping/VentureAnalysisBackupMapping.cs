using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureAnalysisBackupAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureAnalysisBackupMapping : IEntityTypeConfiguration<VentureAnalysisBackup>
{
    public void Configure(EntityTypeBuilder<VentureAnalysisBackup> b)
    {
        b.ToTable("VentureAnalize_1", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.VentureAnalizePkey).HasColumnName("VentureAnalize_Pkey");
        b.Property(x => x.VentureFkey).HasColumnName("Venture_Fkey");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.TblProbabilityFkey).HasColumnName("TblProbability_Fkey");
        b.Property(x => x.IntensityFkey).HasColumnName("Intensity_Fkey");
        b.Property(x => x.CompatibilityFkey).HasColumnName("Compatibility_Fkey");
        b.Property(x => x.ComplexityFkey).HasColumnName("Complexity_Fkey");
        b.Property(x => x.ImediacyFkey).HasColumnName("Imediacy_Fkey");
        b.Property(x => x.DuranceFkey).HasColumnName("Durance_Fkey");
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
    }
}
