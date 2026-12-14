using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskIdentificationAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskIdentificationMapping : IEntityTypeConfiguration<RiskIdentification>
{
    public void Configure(EntityTypeBuilder<RiskIdentification> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Comment).HasMaxLength(1000);
        builder.Property(x => x.TimeRisk).HasMaxLength(50);
        builder.Property(x => x.Identity).HasMaxLength(50);
        builder.Property(x => x.Date).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.InternalRiskTypeIds).IsUnicode(false).HasMaxLength(100);
        builder.Property(x => x.InternalRiskApproachIds).IsUnicode(false).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.RiskDetail)
            .WithMany(x => x.RiskIdentifications)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskDetailId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskHeader)
            .WithMany(x => x.RiskIdentifications)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHeaderId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.InternalRiskType)
            .WithMany(x => x.RiskIdentifications)
            .HasForeignKey(x => new { x.PositionGuid, x.InternalRiskTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
