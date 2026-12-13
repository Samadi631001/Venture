using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacyGroupAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacyGroupMapping : IEntityTypeConfiguration<LegacyGroup>
{
    public void Configure(EntityTypeBuilder<LegacyGroup> b)
    {
        b.ToTable("SYSTEM20", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("GP_PKey").ValueGeneratedOnAdd();
        b.Property(x => x.GPTitle).HasColumnName("GP_Title").HasMaxLength(100).IsRequired();
        b.Property(x => x.GPAccess).HasColumnName("GP_Access").IsUnicode(false);
        b.Property(x => x.GPTYPE).HasColumnName("GP_TYPE");
        b.Property(x => x.SystemId).HasColumnName("SystemId");
        b.Property(x => x.StrProcBox).HasColumnName("StrProcBox").IsUnicode(false).HasMaxLength(400);
    }
}
