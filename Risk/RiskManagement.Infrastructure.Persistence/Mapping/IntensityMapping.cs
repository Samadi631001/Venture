using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.IntensityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class IntensityMapping : IEntityTypeConfiguration<Intensity>
{
    public void Configure(EntityTypeBuilder<Intensity> b)
    {
        b.ToTable("Intensity");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Intensity_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.IntensityFactor).HasColumnName("IntensityFactor");
        b.Property(x => x.IntensityTitle).HasColumnName("IntensityTitle").HasMaxLength(20);
        b.Property(x => x.IntensityRange).HasColumnName("IntensityRange").HasMaxLength(50);
        b.Property(x => x.VentureColumnNameId).HasColumnName("VentureColumnNameId");
        b.Property(x => x.VentureType).HasColumnName("VentureType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureColumnNameAgg.VentureColumnName>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureColumnNameId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
