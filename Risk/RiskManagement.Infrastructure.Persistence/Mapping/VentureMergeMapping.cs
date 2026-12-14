using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureMergeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureMergeMapping : IEntityTypeConfiguration<VentureMerge>
{
    public void Configure(EntityTypeBuilder<VentureMerge> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasOne(x => x.Related)
            .WithMany(x => x.VentureMergesByRelated)
            .HasForeignKey(x => new { x.PositionGuid, x.RelatedId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.Venture)
            .WithMany(x => x.VentureMergesByVenture)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.LastProcessStep)
            .WithMany(x => x.VentureMerges)
            .HasForeignKey(x => new { x.PositionGuid, x.LastProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
