using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureStrategyImpactAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureStrategyImpactMapping : IEntityTypeConfiguration<VentureStrategyImpact>
{
    public void Configure(EntityTypeBuilder<VentureStrategyImpact> b)
    {
        b.ToTable("VentureStrategyImpact");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.VentureId).HasColumnName("VentureId");
        b.Property(x => x.StrategyId).HasColumnName("StrategyId");
        b.Property(x => x.ImpactItemId).HasColumnName("ImpactItemId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureAgg.Venture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.StrategyAgg.Strategy>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.StrategyId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.StraImpactItemAgg.StraImpactItem>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ImpactItemId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
