using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ControlHeaderAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class ControlHeaderMapping : IEntityTypeConfiguration<ControlHeader>
{
    public void Configure(EntityTypeBuilder<ControlHeader> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Date).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.ProcessStep)
            .WithMany(x => x.ControlHeaders)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessPeriod)
            .WithMany(x => x.ControlHeaders)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskDetail)
            .WithMany(x => x.ControlHeaders)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskDetailId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskHeader)
            .WithMany(x => x.ControlHeaders)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHeaderId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
