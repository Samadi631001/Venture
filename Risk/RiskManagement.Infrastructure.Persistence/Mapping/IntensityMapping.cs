using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.IntensityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class IntensityMapping : IEntityTypeConfiguration<Intensity>
{
    public void Configure(EntityTypeBuilder<Intensity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.IntensityTitle).HasMaxLength(20);
        builder.Property(x => x.IntensityRange).HasMaxLength(50);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.VentureColumn)
            .WithMany(x => x.Intensities)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureColumnId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
