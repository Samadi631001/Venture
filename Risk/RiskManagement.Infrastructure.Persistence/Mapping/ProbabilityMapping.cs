using RiskManagement.Domain.ProbabilityAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace RiskManagement.Infrastructure.Persistence.Mapping;
public sealed class ProbabilityMapping : IEntityTypeConfiguration<Probability>
{
    public void Configure(EntityTypeBuilder<Probability> b)
    {
        b.ToTable("Probability");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.Guid).IsUnique();
        b.Property(x => x.Title).IsRequired().HasMaxLength(50);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.HasLegacyReferences).IsConcurrencyToken();
        b.HasIndex(x => new { x.PositionGuid, x.Abbreviation }).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.Property(x => x.LatinDesc).HasMaxLength(50);
        b.Property(x => x.Comment).HasMaxLength(200);
        b.Property(x => x.Abbreviation).IsRequired().HasMaxLength(1);
    }
}
