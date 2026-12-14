using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalAspectAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalAspectMapping : IEntityTypeConfiguration<EnvironmentalAspect>
{
    public void Configure(EntityTypeBuilder<EnvironmentalAspect> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(150);
        builder.Property(x => x.ProcessType).HasDefaultValue((short)0);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
