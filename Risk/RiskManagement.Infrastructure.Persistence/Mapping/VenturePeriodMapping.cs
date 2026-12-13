using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VenturePeriodAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VenturePeriodMapping : IEntityTypeConfiguration<VenturePeriod>
{
    public void Configure(EntityTypeBuilder<VenturePeriod> b)
    {
        b.ToTable("VenturePeriod");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VenturePeriod_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.StartDate).HasColumnName("StartDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.EndDate).HasColumnName("EndDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ClosePeriod).HasColumnName("ClosePeriod");
        b.Property(x => x.PeriodDesc).HasColumnName("PeriodDesc").HasMaxLength(100);
        b.Property(x => x.IsDisplay).HasColumnName("IsDisplay");
        b.Property(x => x.Fkey).HasColumnName("VenturePeriod_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
