using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureStrategyImpactAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureStrategyImpactMapping : IEntityTypeConfiguration<VentureStrategyImpact>
{
    public void Configure(EntityTypeBuilder<VentureStrategyImpact> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.Venture)
            .WithMany(x => x.VentureStrategyImpacts)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskStrategy)
            .WithMany(x => x.VentureStrategyImpacts)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskStrategyId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.StrategyImpactItem)
            .WithMany(x => x.VentureStrategyImpacts)
            .HasForeignKey(x => new { x.PositionGuid, x.StrategyImpactItemId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
