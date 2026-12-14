using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalParameterAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalParameterMapping : IEntityTypeConfiguration<EnvironmentalParameter>
{
    public void Configure(EntityTypeBuilder<EnvironmentalParameter> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Title).HasMaxLength(100);
        builder.Property(x => x.TotalCode).IsUnicode(false).HasMaxLength(50);
        builder.Property(x => x.PollutantTitle).HasMaxLength(200);
        builder.Property(x => x.MeasuringUnit).IsUnicode(false).HasMaxLength(25);
        builder.Property(x => x.AcceptableLimit).IsUnicode(false).HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
