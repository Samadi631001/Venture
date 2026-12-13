using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ControlDetailAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ControlDetailMapping : IEntityTypeConfiguration<ControlDetail>
{
    public void Configure(EntityTypeBuilder<ControlDetail> b)
    {
        b.ToTable("ControlDtl");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ControlDtl_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.ControlHdrFkey).HasColumnName("ControlHdr_Fkey");
        b.Property(x => x.StartDate).HasColumnName("ControlDtl_StartDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.EndDate).HasColumnName("ControlDtl_EndDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ProjectDtlFkey).HasColumnName("ProjectDtl_Fkey");
        b.Property(x => x.Desc).HasColumnName("ControlDtl_Desc").HasMaxLength(300);
        b.Property(x => x.Manabe).HasColumnName("ControlDtl_Manabe").HasMaxLength(1000);
        b.Property(x => x.PersonelExecuteFkey).HasColumnName("PersonelExecute_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.ControlHeaderAgg.ControlHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ControlHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
