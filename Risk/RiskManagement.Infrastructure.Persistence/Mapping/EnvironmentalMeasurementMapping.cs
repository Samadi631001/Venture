using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalMeasurementAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalMeasurementMapping : IEntityTypeConfiguration<EnvironmentalMeasurement>
{
    public void Configure(EntityTypeBuilder<EnvironmentalMeasurement> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.EnvironmentalParameterGuid).HasMaxLength(50);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.EnvironmentalParameter)
            .WithMany(x => x.EnvironmentalMeasurements)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalParameterId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.EnvironmentalAssessmentDetail)
            .WithMany(x => x.EnvironmentalMeasurements)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalAssessmentDetailId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
