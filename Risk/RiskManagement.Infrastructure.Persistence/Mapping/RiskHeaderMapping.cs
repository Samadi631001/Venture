using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskHeaderAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskHeaderMapping : IEntityTypeConfiguration<RiskHeader>
{
    public void Configure(EntityTypeBuilder<RiskHeader> b)
    {
        b.ToTable("RiskHdr");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskHdr_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.Date).HasColumnName("RiskHdr_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.No).HasColumnName("RiskHdr_No");
        b.Property(x => x.TblOfficeFkey).HasColumnName("TblOffice_Fkey");
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.ProcessDorehHdrFkey).HasColumnName("ProcessDorehHdr_Fkey");
        b.Property(x => x.RiskFormsFkey).HasColumnName("RiskForms_Fkey");
        b.Property(x => x.FormHdrOuterFkey).HasColumnName("FormHdrOuter_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.FlwProcessBoxAgg.FlwProcessBox>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.FlwProcessBoxFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessDorehHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskFormAgg.RiskForm>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskFormsFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
