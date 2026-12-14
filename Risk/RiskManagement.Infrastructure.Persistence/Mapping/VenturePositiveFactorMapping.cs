using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VenturePositiveFactorAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VenturePositiveFactorMapping : IEntityTypeConfiguration<VenturePositiveFactor>
{
    public void Configure(EntityTypeBuilder<VenturePositiveFactor> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.Venture)
            .WithMany(x => x.VenturePositiveFactors)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.PositiveRiskTypeInside)
            .WithMany(x => x.VenturePositiveFactors)
            .HasForeignKey(x => new { x.PositionGuid, x.PositiveRiskTypeInsideId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
