using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RelationOfficeVentureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RelationOfficeVentureMapping : IEntityTypeConfiguration<RelationOfficeVenture>
{
    public void Configure(EntityTypeBuilder<RelationOfficeVenture> b)
    {
        b.ToTable("RelationOfficeVenture");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RelationOfficeVenture_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.OfficeFkey).HasColumnName("Office_Fkey");
        b.Property(x => x.RelationPersVentureFkey).HasColumnName("RelationPersVenture_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RelationPersVentureAgg.RelationPersVenture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RelationPersVentureFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
