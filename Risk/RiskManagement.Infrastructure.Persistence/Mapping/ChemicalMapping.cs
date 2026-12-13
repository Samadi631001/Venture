using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ChemicalAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ChemicalMapping : IEntityTypeConfiguration<Chemical>
{
    public void Configure(EntityTypeBuilder<Chemical> b)
    {
        b.ToTable("Chemical");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Chemical_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PershianDesc).HasColumnName("Chemical_PershianDesc").HasMaxLength(100);
        b.Property(x => x.DisplayDoc).HasColumnName("Chemical_DisplayDoc").HasMaxLength(200);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
