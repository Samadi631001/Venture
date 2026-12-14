using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.InternalRiskTypeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class InternalRiskTypeMapping : IEntityTypeConfiguration<InternalRiskType>
{
    public void Configure(EntityTypeBuilder<InternalRiskType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(50);
        builder.Property(x => x.RiskGroupName).IsFixedLength().HasMaxLength(40);
        builder.Property(x => x.Comment1).HasMaxLength(1000);
        builder.Property(x => x.Comment2).HasMaxLength(1000);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
