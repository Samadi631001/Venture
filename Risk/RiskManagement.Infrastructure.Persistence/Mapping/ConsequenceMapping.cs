using RiskManagement.Domain.ConsequenceAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace RiskManagement.Infrastructure.Persistence.Mapping;
public class ConsequenceMapping : IEntityTypeConfiguration<Consequence>
{
    public void Configure(EntityTypeBuilder<Consequence> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.HasLegacyReferences).IsConcurrencyToken();
        builder.HasIndex(x => new { x.PositionGuid, x.Title }).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.Property(x => x.LatinDesc).HasMaxLength(50);
        builder.Property(x => x.Comment).HasMaxLength(200);
    }
}
