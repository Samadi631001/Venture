using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureMapping : IEntityTypeConfiguration<Venture>
{
    public void Configure(EntityTypeBuilder<Venture> b)
    {
        b.ToTable("Venture");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Venture_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.UserGroupFkey).HasColumnName("UserGroup_Fkey");
        b.Property(x => x.RiskTypeInsideFkey).HasColumnName("RiskTypeInside_Fkey");
        b.Property(x => x.OfficeFkey).HasColumnName("Office_Fkey");
        b.Property(x => x.FormNumber).HasColumnName("FormNumber").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.Vtype).HasColumnName("Vtype");
        b.Property(x => x.Descript).HasColumnName("Descript").HasMaxLength(2000);
        b.Property(x => x.VentureIdentity).HasColumnName("VentureIdentity");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.DateWrite).HasColumnName("DateWrite").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.ProcessDorehHdrFkey).HasColumnName("ProcessDorehHdr_Fkey");
        b.Property(x => x.ImpactFkey).HasColumnName("Impact_Fkey");
        b.Property(x => x.TypeSend).HasColumnName("TypeSend");
        b.Property(x => x.PeriodFkey).HasColumnName("Period_Fkey");
        b.Property(x => x.VentureResponseFkey).HasColumnName("VentureResponse_Fkey");
        b.Property(x => x.TopReport).HasColumnName("TopReport");
        b.Property(x => x.ManageChangeNo).HasColumnName("ManageChangeNo").HasMaxLength(11);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskTypeInsideAgg.RiskTypeInside>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskTypeInsideFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.FlwProcessBoxAgg.FlwProcessBox>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.FlwProcessBoxFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessDorehHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ImpactAgg.Impact>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ImpactFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.VenturePeriodAgg.VenturePeriod>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.PeriodFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.VentureResponseAgg.VentureResponse>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureResponseFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
