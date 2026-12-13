using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.CompatibilityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class CompatibilityMapping : IEntityTypeConfiguration<Compatibility>
{
    public void Configure(EntityTypeBuilder<Compatibility> b)
    {
        b.ToTable("Compatibility");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Compatibility_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.CompatibilityDesc).HasColumnName("CompatibilityDesc").HasMaxLength(100);
        b.Property(x => x.CompatibilityNo).HasColumnName("CompatibilityNo");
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
