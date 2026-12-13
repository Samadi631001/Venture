using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvFeatureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvFeatureMapping : IEntityTypeConfiguration<EnvFeature>
{
    public void Configure(EntityTypeBuilder<EnvFeature> b)
    {
        b.ToTable("EnvFeature");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvFeature_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("EnvFeature_Desc").HasMaxLength(150);
        b.Property(x => x.PType).HasColumnName("EnvFeature_PType").HasDefaultValue((short)0);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
