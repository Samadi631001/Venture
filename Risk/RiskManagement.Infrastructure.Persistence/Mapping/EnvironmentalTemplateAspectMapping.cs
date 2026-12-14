using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvironmentalTemplateAspectAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class EnvironmentalTemplateAspectMapping : IEntityTypeConfiguration<EnvironmentalTemplateAspect>
{
    public void Configure(EntityTypeBuilder<EnvironmentalTemplateAspect> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.EnvironmentalTemplateActivity)
            .WithMany(x => x.EnvironmentalTemplateAspects)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalTemplateActivityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
