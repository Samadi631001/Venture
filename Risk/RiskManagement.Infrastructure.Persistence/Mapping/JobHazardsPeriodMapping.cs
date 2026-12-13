using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardsPeriodAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class JobHazardsPeriodMapping : IEntityTypeConfiguration<JobHazardsPeriod>
{
    public void Configure(EntityTypeBuilder<JobHazardsPeriod> b)
    {
        b.ToTable("JobHazardsPeriod");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.StartDate).HasColumnName("StartDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.EndDate).HasColumnName("EndDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ClosePeriod).HasColumnName("ClosePeriod");
        b.Property(x => x.PeriodDesc).HasColumnName("PeriodDesc").HasMaxLength(100);
        b.Property(x => x.IsDisplay).HasColumnName("IsDisplay");
        b.Property(x => x.JobHazardsPeriodId).HasColumnName("JobHazardsPeriodId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
