using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureRelationAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureRelationMapping : IEntityTypeConfiguration<VentureRelation>
{
    public void Configure(EntityTypeBuilder<VentureRelation> b)
    {
        b.ToTable("VentureRelation");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VentureRelation_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.VRName).HasColumnName("VRName").HasMaxLength(50);
        b.Property(x => x.OfficeFkey).HasColumnName("Office_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
