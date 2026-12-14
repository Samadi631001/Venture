using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.DurationAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class DurationMapping : IEntityTypeConfiguration<Duration>
{
    public void Configure(EntityTypeBuilder<Duration> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.DurationDescription).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
