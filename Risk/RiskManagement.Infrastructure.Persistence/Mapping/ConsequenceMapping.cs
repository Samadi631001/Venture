using RiskManagement.Domain.ConsequenceAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace RiskManagement.Infrastructure.Persistence.Mapping;
public sealed class ConsequenceMapping : IEntityTypeConfiguration<Consequence>
{
    public void Configure(EntityTypeBuilder<Consequence> b)
    {
        b.ToTable("Consequence");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.Guid).IsUnique();
        b.Property(x => x.Title).IsRequired().HasMaxLength(50);
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.HasLegacyReferences).IsConcurrencyToken();
        b.HasIndex(x => new { x.PositionGuid, x.Title }).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.Property(x => x.LatinDesc).HasMaxLength(50);
        b.Property(x => x.Comment).HasMaxLength(200);
    }
}
