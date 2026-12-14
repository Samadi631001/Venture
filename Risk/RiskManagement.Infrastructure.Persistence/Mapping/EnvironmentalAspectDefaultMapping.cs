using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalAspectDefaultAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalAspectDefaultMapping : IEntityTypeConfiguration<EnvironmentalAspectDefault>
{
    public void Configure(EntityTypeBuilder<EnvironmentalAspectDefault> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.StartDate).IsUnicode(false).IsFixedLength().HasMaxLength(4);
        builder.Property(x => x.EndDate).IsUnicode(false).IsFixedLength().HasMaxLength(4);
        builder.Property(x => x.Series).IsUnicode(false).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
