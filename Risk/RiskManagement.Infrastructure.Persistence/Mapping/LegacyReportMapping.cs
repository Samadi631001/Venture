using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacyReportAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacyReportMapping : IEntityTypeConfiguration<LegacyReport>
{
    public void Configure(EntityTypeBuilder<LegacyReport> b)
    {
        b.ToTable("SYSTEMReport", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("p_key").ValueGeneratedOnAdd();
        b.Property(x => x.RecType).HasColumnName("rec_type");
        b.Property(x => x.Parent).HasColumnName("parent");
        b.Property(x => x.Title).HasColumnName("title").IsUnicode(false).HasMaxLength(300);
        b.Property(x => x.Bank).HasColumnName("bank").IsUnicode(false).HasMaxLength(200);
        b.Property(x => x.Banktype).HasColumnName("banktype");
        b.Property(x => x.Bankflag).HasColumnName("bankflag").IsUnicode(false).HasMaxLength(50);
        b.Property(x => x.PaperSize).HasColumnName("paper_size").IsUnicode(false).HasMaxLength(50);
        b.Property(x => x.PaperType).HasColumnName("paper_type");
        b.Property(x => x.RepKind).HasColumnName("rep_kind");
        b.Property(x => x.Mahdudeh).HasColumnName("mahdudeh");
        b.Property(x => x.Allform).HasColumnName("allform");
        b.Property(x => x.Isgroup).HasColumnName("isgroup");
        b.Property(x => x.Tarbank).HasColumnName("tarbank");
        b.Property(x => x.Report).HasColumnName("report");
        b.Property(x => x.RepUser).HasColumnName("rep_user").IsUnicode(false).HasMaxLength(100);
        b.Property(x => x.SystemId).HasColumnName("SystemId");
    }
}
