using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.CompatibilityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class CompatibilityMapping : IEntityTypeConfiguration<Compatibility>
{
    public void Configure(EntityTypeBuilder<Compatibility> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.CompatibilityDescription).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.VentureColumn)
            .WithMany(x => x.Compatibilities)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureColumnId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
