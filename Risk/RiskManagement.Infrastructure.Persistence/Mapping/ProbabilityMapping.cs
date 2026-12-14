using RiskManagement.Domain.ProbabilityAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace RiskManagement.Infrastructure.Persistence.Mapping;
public class ProbabilityMapping : IEntityTypeConfiguration<Probability>
{
    public void Configure(EntityTypeBuilder<Probability> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.HasLegacyReferences).IsConcurrencyToken();
        builder.HasIndex(x => new { x.PositionGuid, x.Abbreviation }).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.Property(x => x.LatinDesc).HasMaxLength(50);
        builder.Property(x => x.Comment).HasMaxLength(200);
        builder.Property(x => x.Abbreviation).IsRequired().HasMaxLength(1);
    }
}
