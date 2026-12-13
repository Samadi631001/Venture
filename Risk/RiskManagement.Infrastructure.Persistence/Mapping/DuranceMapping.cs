using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.DuranceAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class DuranceMapping : IEntityTypeConfiguration<Durance>
{
    public void Configure(EntityTypeBuilder<Durance> b)
    {
        b.ToTable("Durance");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Durance_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.DuranceDesc).HasColumnName("DuranceDesc").HasMaxLength(100);
        b.Property(x => x.DuranceNo).HasColumnName("DuranceNo");
        b.Property(x => x.VentureType).HasColumnName("VentureType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
