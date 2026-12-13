using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VenturePositiveAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VenturePositiveMapping : IEntityTypeConfiguration<VenturePositive>
{
    public void Configure(EntityTypeBuilder<VenturePositive> b)
    {
        b.ToTable("VenturePositive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VenturePositive_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.VentureFkey).HasColumnName("Venture_Fkey");
        b.Property(x => x.Desc).HasColumnName("VenturePositive_Desc").HasMaxLength(1000);
        b.Property(x => x.VenturePtype).HasColumnName("Venture_Ptype");
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.PositiveRiskTypeInsideId).HasColumnName("PositiveRiskTypeInsideId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureAgg.Venture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskTypeInsideAgg.RiskTypeInside>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.PositiveRiskTypeInsideId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
