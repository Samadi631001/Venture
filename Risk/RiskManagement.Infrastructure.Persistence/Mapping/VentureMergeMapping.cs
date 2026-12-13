using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureMergeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureMergeMapping : IEntityTypeConfiguration<VentureMerge>
{
    public void Configure(EntityTypeBuilder<VentureMerge> b)
    {
        b.ToTable("VentureMerge");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ID").ValueGeneratedOnAdd();
        b.Property(x => x.VentureFkey).HasColumnName("Venture_Fkey");
        b.Property(x => x.Fkey).HasColumnName("VentureMerge_Fkey");
        b.HasOne<global::RiskManagement.Domain.VentureAgg.Venture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.Fkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.LastFlwProcBoxFkey).HasColumnName("lastFlwProcBox_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureAgg.Venture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.FlwProcessBoxAgg.FlwProcessBox>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.LastFlwProcBoxFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
