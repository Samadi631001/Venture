using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacyOfficeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacyOfficeMapping : IEntityTypeConfiguration<LegacyOffice>
{
    public void Configure(EntityTypeBuilder<LegacyOffice> b)
    {
        b.ToTable("Tbl_Office", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("PK_OfficeID").ValueGeneratedOnAdd();
        b.Property(x => x.OfficeName).HasColumnName("OfficeName").HasMaxLength(255);
        b.Property(x => x.ParentID).HasColumnName("Parent_ID");
        b.Property(x => x.Level).HasColumnName("Level");
        b.Property(x => x.VahedKol).HasColumnName("VahedKol");
        b.Property(x => x.Officenamekol).HasColumnName("officenamekol").HasMaxLength(200);
    }
}
