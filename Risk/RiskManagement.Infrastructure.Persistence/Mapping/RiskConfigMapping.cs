using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskConfigAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskConfigMapping : IEntityTypeConfiguration<RiskConfig>
{
    public void Configure(EntityTypeBuilder<RiskConfig> b)
    {
        b.ToTable("Config");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.AdminParam).HasColumnName("AdminParam").HasMaxLength(50);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
