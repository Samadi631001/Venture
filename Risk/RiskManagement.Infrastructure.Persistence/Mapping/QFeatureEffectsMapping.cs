using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.QFeatureEffectsAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class QFeatureEffectsMapping : IEntityTypeConfiguration<QFeatureEffects>
{
    public void Configure(EntityTypeBuilder<QFeatureEffects> b)
    {
        b.ToTable("QFeatureEffects");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.ParameterFeatureEffectsId).HasColumnName("ParameterFeatureEffectsId");
        b.Property(x => x.ParameterQtyFeatureEffectsId).HasColumnName("ParameterQtyFeatureEffectsId");
        b.Property(x => x.EnvFeatureAndEffectsDtlId).HasColumnName("EnvFeatureAndEffectsDtlId");
        b.Property(x => x.Amount).HasColumnName("Amount");
        b.Property(x => x.ParameterFeatureEffectsGuid).HasColumnName("ParameterFeatureEffectsGuid").HasMaxLength(50);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.ParameterFeatureEffectsAgg.ParameterFeatureEffects>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ParameterFeatureEffectsId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg.EnvFeatureAndEffectsDtl>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.EnvFeatureAndEffectsDtlId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
