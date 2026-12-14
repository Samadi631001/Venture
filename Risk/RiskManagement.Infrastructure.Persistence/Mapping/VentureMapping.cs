using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureMapping : IEntityTypeConfiguration<Venture>
{
    public void Configure(EntityTypeBuilder<Venture> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.FormNumber).IsUnicode(false).HasMaxLength(10);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.DateWrite).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.ManageChangeNo).HasMaxLength(11);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.InternalRiskType)
            .WithMany(x => x.Ventures)
            .HasForeignKey(x => new { x.PositionGuid, x.InternalRiskTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessStep)
            .WithMany(x => x.Ventures)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessPeriod)
            .WithMany(x => x.Ventures)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Impact)
            .WithMany(x => x.Ventures)
            .HasForeignKey(x => new { x.PositionGuid, x.ImpactId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Period)
            .WithMany(x => x.Ventures)
            .HasForeignKey(x => new { x.PositionGuid, x.PeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.VentureResponse)
            .WithMany(x => x.Ventures)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureResponseId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
