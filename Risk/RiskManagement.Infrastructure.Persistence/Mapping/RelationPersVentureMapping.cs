using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RelationPersVentureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RelationPersVentureMapping : IEntityTypeConfiguration<RelationPersVenture>
{
    public void Configure(EntityTypeBuilder<RelationPersVenture> b)
    {
        b.ToTable("RelationPersVenture");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RelationPersVenture_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
