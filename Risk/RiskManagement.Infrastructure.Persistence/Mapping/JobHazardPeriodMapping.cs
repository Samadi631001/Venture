using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardPeriodAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class JobHazardPeriodMapping : IEntityTypeConfiguration<JobHazardPeriod>
{
    public void Configure(EntityTypeBuilder<JobHazardPeriod> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.StartDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.EndDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PeriodDescription).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
