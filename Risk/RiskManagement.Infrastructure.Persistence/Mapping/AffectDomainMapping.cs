using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.AffectDomainAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class AffectDomainMapping : IEntityTypeConfiguration<AffectDomain>
{
    public void Configure(EntityTypeBuilder<AffectDomain> b)
    {
        b.ToTable("AffectDomain");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("AffectDomainId").ValueGeneratedOnAdd();
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(50);
        b.Property(x => x.Score).HasColumnName("Score");
        b.Property(x => x.VentureType).HasColumnName("VentureType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
