using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardsHeaderAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class JobHazardsHeaderMapping : IEntityTypeConfiguration<JobHazardsHeader>
{
    public void Configure(EntityTypeBuilder<JobHazardsHeader> b)
    {
        b.ToTable("JobHazardsHdr");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.Creator).HasColumnName("Creator");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(500);
        b.Property(x => x.HazarsTypeId).HasColumnName("HazarsTypeId");
        b.Property(x => x.OfficeId).HasColumnName("OfficeId");
        b.Property(x => x.FormNumber).HasColumnName("FormNumber");
        b.Property(x => x.FormDate).HasColumnName("FormDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ProcessDorehHdrId).HasColumnName("ProcessDorehHdrId");
        b.Property(x => x.FlwProcBoxId).HasColumnName("FlwProcBoxId");
        b.Property(x => x.NormalType).HasColumnName("NormalType");
        b.Property(x => x.TypeSend).HasColumnName("TypeSend");
        b.Property(x => x.JobHazardsPeriodId).HasColumnName("JobHazardsPeriodId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.HazardTypeAgg.HazardType>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.HazarsTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessDorehHdrId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.FlwProcessBoxAgg.FlwProcessBox>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.FlwProcBoxId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.JobHazardsPeriodAgg.JobHazardsPeriod>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardsPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
