using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureControlTypeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureControlTypeMapping : IEntityTypeConfiguration<VentureControlType>
{
    public void Configure(EntityTypeBuilder<VentureControlType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ControlDescription).HasMaxLength(20);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
