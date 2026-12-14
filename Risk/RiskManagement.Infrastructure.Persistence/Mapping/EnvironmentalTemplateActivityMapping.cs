using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalTemplateActivityMapping : IEntityTypeConfiguration<EnvironmentalTemplateActivity>
{
    public void Configure(EntityTypeBuilder<EnvironmentalTemplateActivity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.EnvironmentalActivity)
            .WithMany(x => x.EnvironmentalTemplateActivities)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalActivityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.EnvironmentalTemplateUnit)
            .WithMany(x => x.EnvironmentalTemplateActivities)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalTemplateUnitId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
