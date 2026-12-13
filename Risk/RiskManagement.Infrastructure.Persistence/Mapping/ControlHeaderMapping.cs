using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ControlHeaderAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ControlHeaderMapping : IEntityTypeConfiguration<ControlHeader>
{
    public void Configure(EntityTypeBuilder<ControlHeader> b)
    {
        b.ToTable("ControlHdr");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ControlHdr_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.Date).HasColumnName("ControlHdr_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ProjectFkey).HasColumnName("Project_Fkey");
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.ProcessDorehHdrFkey).HasColumnName("ProcessDorehHdr_Fkey");
        b.Property(x => x.Number).HasColumnName("ControlHdr_Number");
        b.Property(x => x.RiskDtlFkey).HasColumnName("RiskDtl_Fkey");
        b.Property(x => x.RiskHdrFkey).HasColumnName("RiskHdr_Fkey");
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
        b.HasOne<global::RiskManagement.Domain.RiskDetailAgg.RiskDetail>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskDtlFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskHeaderAgg.RiskHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
