using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskStrategyAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskStrategyMapping : IEntityTypeConfiguration<RiskStrategy>
{
    public void Configure(EntityTypeBuilder<RiskStrategy> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.LatinName).IsUnicode(false).HasMaxLength(4);
        builder.Property(x => x.Title).HasMaxLength(70);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
