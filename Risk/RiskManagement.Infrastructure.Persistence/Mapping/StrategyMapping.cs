using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.StrategyAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class StrategyMapping : IEntityTypeConfiguration<Strategy>
{
    public void Configure(EntityTypeBuilder<Strategy> b)
    {
        b.ToTable("Strategies");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.LatinName).HasColumnName("LatinName").IsUnicode(false).HasMaxLength(4);
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(70);
        b.Property(x => x.QSPMScore).HasColumnName("QSPM_Score");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
