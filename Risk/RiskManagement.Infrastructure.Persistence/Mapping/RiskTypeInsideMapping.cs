using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskTypeInsideAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskTypeInsideMapping : IEntityTypeConfiguration<RiskTypeInside>
{
    public void Configure(EntityTypeBuilder<RiskTypeInside> b)
    {
        b.ToTable("RiskTypeInside");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskTypeInside_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("RiskTypeInside_Desc").HasMaxLength(50);
        b.Property(x => x.Type).HasColumnName("RiskTypeInside_Type");
        b.Property(x => x.RiskGroupName).HasColumnName("RiskGroupName").IsFixedLength().HasMaxLength(40);
        b.Property(x => x.Comment1).HasColumnName("RiskTypeInside_Comment1").HasMaxLength(1000);
        b.Property(x => x.Comment2).HasColumnName("RiskTypeInside_Comment2").HasMaxLength(1000);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
