using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacyMenuAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacyMenuMapping : IEntityTypeConfiguration<LegacyMenu>
{
    public void Configure(EntityTypeBuilder<LegacyMenu> b)
    {
        b.ToTable("SYSTEM4", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("pk_file").ValueGeneratedOnAdd();
        b.Property(x => x.PkNo).HasColumnName("pk_no");
        b.Property(x => x.RADIF).HasColumnName("RADIF");
        b.Property(x => x.Parent).HasColumnName("parent");
        b.Property(x => x.Explore).HasColumnName("explore").HasMaxLength(50);
        b.Property(x => x.ProgKind).HasColumnName("prog_kind");
        b.Property(x => x.Secad).HasColumnName("secad").IsUnicode(false).IsFixedLength().HasMaxLength(1);
        b.Property(x => x.Flag).HasColumnName("flag");
        b.Property(x => x.IsLastLevel).HasColumnName("IsLastLevel");
        b.Property(x => x.SystemId).HasColumnName("SystemId");
    }
}
