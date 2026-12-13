using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.StraImpactItemAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class StraImpactItemMapping : IEntityTypeConfiguration<StraImpactItem>
{
    public void Configure(EntityTypeBuilder<StraImpactItem> b)
    {
        b.ToTable("StraImpactItem");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(50);
        b.Property(x => x.Score).HasColumnName("Score");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
