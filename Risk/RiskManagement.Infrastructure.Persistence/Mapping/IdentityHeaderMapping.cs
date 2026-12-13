using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.IdentityHeaderAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class IdentityHeaderMapping : IEntityTypeConfiguration<IdentityHeader>
{
    public void Configure(EntityTypeBuilder<IdentityHeader> b)
    {
        b.ToTable("IdentityHdr");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("IdentityHdr_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.RiskDtlFkey).HasColumnName("RiskDtl_Fkey");
        b.Property(x => x.RiskHdrFkey).HasColumnName("RiskHdr_Fkey");
        b.Property(x => x.LocationType).HasColumnName("IdentityHdr_LocationType");
        b.Property(x => x.Comment).HasColumnName("IdentityHdr_Comment").HasMaxLength(1000);
        b.Property(x => x.TimeRisk).HasColumnName("IdentityHdr_TimeRisk").HasMaxLength(50);
        b.Property(x => x.Identity).HasColumnName("IdentityHdr_Identity").HasMaxLength(50);
        b.Property(x => x.Date).HasColumnName("IdentityHdr_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.RiskTypeInsideListFkey).HasColumnName("RiskTypeInside_ListFkey").IsUnicode(false).HasMaxLength(100);
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.RiskTypeInsideListRoykardFkey).HasColumnName("RiskTypeInside_ListRoykardFkey").IsUnicode(false).HasMaxLength(100);
        b.Property(x => x.RiskTypeInsideFkey).HasColumnName("RiskTypeInside_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskDetailAgg.RiskDetail>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskDtlFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskHeaderAgg.RiskHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskTypeInsideAgg.RiskTypeInside>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskTypeInsideFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
