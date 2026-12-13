using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskMainAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskMainMapping : IEntityTypeConfiguration<RiskMain>
{
    public void Configure(EntityTypeBuilder<RiskMain> b)
    {
        b.ToTable("RiskMain");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskMain_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.RiskFormsFkey).HasColumnName("RiskForms_Fkey");
        b.Property(x => x.Date).HasColumnName("RiskMain_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.PType).HasColumnName("RiskMain_pType");
        b.Property(x => x.GroupDesc).HasColumnName("RiskMain_GroupDesc").HasMaxLength(200);
        b.Property(x => x.Desc).HasColumnName("RiskMain_Desc").HasMaxLength(500);
        b.Property(x => x.Payamad1).HasColumnName("RiskMain_Payamad1").HasMaxLength(200);
        b.Property(x => x.Payamad2).HasColumnName("RiskMain_Payamad2").HasMaxLength(200);
        b.Property(x => x.Payamad3).HasColumnName("RiskMain_Payamad3").HasMaxLength(200);
        b.Property(x => x.Comment).HasColumnName("RiskMain_Comment");
        b.Property(x => x.TimeRisk).HasColumnName("RiskMain_TimeRisk");
        b.Property(x => x.LocationType).HasColumnName("RiskMain_LocationType");
        b.Property(x => x.Identity).HasColumnName("RiskMain_Identity");
        b.Property(x => x.RiskTypeInsideFkey).HasColumnName("RiskTypeInside_Fkey");
        b.Property(x => x.OfficeFkey).HasColumnName("Office_Fkey");
        b.Property(x => x.RiskTypeFkey).HasColumnName("RiskType_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskFormAgg.RiskForm>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskFormsFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskTypeInsideAgg.RiskTypeInside>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskTypeInsideFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskTypeAgg.RiskType>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskTypeFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
