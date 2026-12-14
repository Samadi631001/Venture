using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalAssessmentDetailMapping : IEntityTypeConfiguration<EnvironmentalAssessmentDetail>
{
    public void Configure(EntityTypeBuilder<EnvironmentalAssessmentDetail> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.DangerType).HasMaxLength(50);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.EnvironmentalAssessment)
            .WithMany(x => x.EnvironmentalAssessmentDetails)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalAssessmentId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.EnvironmentalActivity)
            .WithMany(x => x.EnvironmentalAssessmentDetails)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalActivityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
