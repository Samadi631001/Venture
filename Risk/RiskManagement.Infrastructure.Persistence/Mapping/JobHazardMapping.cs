using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class JobHazardMapping : IEntityTypeConfiguration<JobHazard>
{
    public void Configure(EntityTypeBuilder<JobHazard> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.Title).HasMaxLength(500);
        builder.Property(x => x.FormDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.HazardType)
            .WithMany(x => x.JobHazards)
            .HasForeignKey(x => new { x.PositionGuid, x.HazardTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessPeriod)
            .WithMany(x => x.JobHazards)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessStep)
            .WithMany(x => x.JobHazards)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.JobHazardPeriod)
            .WithMany(x => x.JobHazards)
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardPeriodId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
