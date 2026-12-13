using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ImediacyAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ImediacyMapping : IEntityTypeConfiguration<Imediacy>
{
    public void Configure(EntityTypeBuilder<Imediacy> b)
    {
        b.ToTable("Imediacy");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Imediacy_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.ImediacyDesc).HasColumnName("ImediacyDesc").HasMaxLength(100);
        b.Property(x => x.ImediacyNo).HasColumnName("ImediacyNo");
        b.Property(x => x.VentureType).HasColumnName("VentureType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
