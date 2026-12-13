using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.HazardTypeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class HazardTypeMapping : IEntityTypeConfiguration<HazardType>
{
    public void Configure(EntityTypeBuilder<HazardType> b)
    {
        b.ToTable("HazarsType");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(50);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
