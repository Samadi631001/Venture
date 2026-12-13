using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvEffectsListAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvEffectsListMapping : IEntityTypeConfiguration<EnvEffectsList>
{
    public void Configure(EntityTypeBuilder<EnvEffectsList> b)
    {
        b.ToTable("EnvEffectsList");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvEffectsList_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.TableValueFkey).HasColumnName("TableValue_Fkey");
        b.Property(x => x.EnvFeatureAndEffectsDtlFkey).HasColumnName("EnvFeatureAndEffectsDtl_Fkey");
        b.Property(x => x.Type).HasColumnName("EnvEffectsList_Type");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg.EnvFeatureAndEffectsDtl>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.EnvFeatureAndEffectsDtlFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
