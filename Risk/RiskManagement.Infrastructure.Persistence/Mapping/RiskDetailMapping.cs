using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskDetailAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskDetailMapping : IEntityTypeConfiguration<RiskDetail>
{
    public void Configure(EntityTypeBuilder<RiskDetail> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(200);
        builder.Property(x => x.ApproachIds).IsUnicode(false).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.RiskHeader)
            .WithMany(x => x.RiskDetails)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHeaderId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskType)
            .WithMany(x => x.RiskDetails)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Consequence)
            .WithMany(x => x.RiskDetails)
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Probability)
            .WithMany(x => x.RiskDetails)
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
