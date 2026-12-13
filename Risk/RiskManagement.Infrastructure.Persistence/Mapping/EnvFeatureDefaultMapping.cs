using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvFeatureDefaultAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvFeatureDefaultMapping : IEntityTypeConfiguration<EnvFeatureDefault>
{
    public void Configure(EntityTypeBuilder<EnvFeatureDefault> b)
    {
        b.ToTable("EnvFeatureDefault");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvFeatureDefault_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Value).HasColumnName("EnvFeatureDefault_Value");
        b.Property(x => x.StartDate).HasColumnName("EnvFeatureDefault_StartDate").IsUnicode(false).IsFixedLength().HasMaxLength(4);
        b.Property(x => x.EndDate).HasColumnName("EnvFeatureDefault_EndDate").IsUnicode(false).IsFixedLength().HasMaxLength(4);
        b.Property(x => x.Series).HasColumnName("EnvFeatureDefault_Series").IsUnicode(false).HasMaxLength(100);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
