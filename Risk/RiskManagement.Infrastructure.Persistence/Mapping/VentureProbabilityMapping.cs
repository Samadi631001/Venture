using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureProbabilityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureProbabilityMapping : IEntityTypeConfiguration<VentureProbability>
{
    public void Configure(EntityTypeBuilder<VentureProbability> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ProbabilityDescription).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.VentureColumn)
            .WithMany(x => x.VentureProbabilities)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureColumnId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
