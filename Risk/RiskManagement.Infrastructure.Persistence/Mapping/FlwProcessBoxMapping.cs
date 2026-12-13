using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.FlwProcessBoxAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class FlwProcessBoxMapping : IEntityTypeConfiguration<FlwProcessBox>
{
    public void Configure(EntityTypeBuilder<FlwProcessBox> b)
    {
        b.ToTable("FlwProcessBox");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("FlwProcessBox_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc1).HasColumnName("FlwProcessBox_Desc1").HasMaxLength(50);
        b.Property(x => x.Desc2).HasColumnName("FlwProcessBox_Desc2").HasMaxLength(100);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
