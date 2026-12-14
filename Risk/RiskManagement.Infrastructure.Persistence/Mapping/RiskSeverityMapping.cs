using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskSeverityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskSeverityMapping : IEntityTypeConfiguration<RiskSeverity>
{
    public void Configure(EntityTypeBuilder<RiskSeverity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(50);
        builder.Property(x => x.Abbreviation).IsUnicode(false).HasMaxLength(2);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.Approach)
            .WithMany(x => x.RiskSeverities)
            .HasForeignKey(x => new { x.PositionGuid, x.ApproachId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
