using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalEffectLinkAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalEffectLinkMapping : IEntityTypeConfiguration<EnvironmentalEffectLink>
{
    public void Configure(EntityTypeBuilder<EnvironmentalEffectLink> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.EnvironmentalAssessmentDetail)
            .WithMany(x => x.EnvironmentalEffectLinks)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalAssessmentDetailId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
