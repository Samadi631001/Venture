using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ConfigDisplayAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ConfigDisplayMapping : IEntityTypeConfiguration<ConfigDisplay>
{
    public void Configure(EntityTypeBuilder<ConfigDisplay> b)
    {
        b.ToTable("ConfigDisplay");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ConfigDisplay_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.UserFkey).HasColumnName("User_Fkey");
        b.Property(x => x.ImagePath).HasColumnName("ImagePath").HasMaxLength(500);
        b.Property(x => x.StyleIndex).HasColumnName("StyleIndex");
        b.Property(x => x.SystemId).HasColumnName("SystemId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
