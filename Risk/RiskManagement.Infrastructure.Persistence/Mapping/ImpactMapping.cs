using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ImpactAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ImpactMapping : IEntityTypeConfiguration<Impact>
{
    public void Configure(EntityTypeBuilder<Impact> b)
    {
        b.ToTable("Impact");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Impact_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("Impact_Desc").HasMaxLength(50);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
