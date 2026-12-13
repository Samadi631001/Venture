using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvEffectsAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvEffectsMapping : IEntityTypeConfiguration<EnvEffects>
{
    public void Configure(EntityTypeBuilder<EnvEffects> b)
    {
        b.ToTable("EnvEffects");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvEffects_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("EnvEffects_Desc").HasMaxLength(150);
        b.Property(x => x.Ptype).HasColumnName("EnvEffects_Ptype").HasDefaultValue((short)0);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
