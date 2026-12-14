using RiskManagement.Domain.RiskTypeAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace RiskManagement.Infrastructure.Persistence.Mapping;
public class RiskTypeMapping : IEntityTypeConfiguration<RiskType>
{
    public void Configure(EntityTypeBuilder<RiskType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(300);
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.HasLegacyReferences).IsConcurrencyToken();
        builder.HasIndex(x => new { x.PositionGuid, x.Title }).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();

    }
}
