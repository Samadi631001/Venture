using RiskManagement.Domain.RiskTypeAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace RiskManagement.Infrastructure.Persistence.Mapping;
public sealed class RiskTypeMapping : IEntityTypeConfiguration<RiskType>
{
    public void Configure(EntityTypeBuilder<RiskType> b)
    {
        b.ToTable("RiskType");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.Guid).IsUnique();
        b.Property(x => x.Title).IsRequired().HasMaxLength(300);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.HasLegacyReferences).IsConcurrencyToken();
        b.HasIndex(x => new { x.PositionGuid, x.Title }).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();

    }
}
