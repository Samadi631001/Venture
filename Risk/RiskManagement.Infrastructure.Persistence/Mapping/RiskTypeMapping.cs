using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace RiskManagement;
public sealed class RiskTypeMapping : IEntityTypeConfiguration<RiskTypeEntity>
{
    public void Configure(EntityTypeBuilder<RiskTypeEntity> b)
    {
        b.ToTable("RiskType");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(300);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.HasLegacyReferences).IsConcurrencyToken();
        b.HasIndex(x => new { x.PositionGuid, x.Title }).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();

    }
}
