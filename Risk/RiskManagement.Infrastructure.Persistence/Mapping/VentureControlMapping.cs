using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureControlAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureControlMapping : IEntityTypeConfiguration<VentureControl>
{
    public void Configure(EntityTypeBuilder<VentureControl> builder)
    {
        builder.HasOne(x=>x.JobHazard).WithMany(x=>x.VentureControls)
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x=>x.EnvironmentalAssessmentDetail).WithMany(x=>x.VentureControls)
            .HasForeignKey(x => new { x.PositionGuid, x.EnvironmentalAssessmentDetailId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(200);
        builder.Property(x => x.Comment).HasMaxLength(2000);
        builder.Property(x => x.Number).HasMaxLength(20);
        builder.Property(x => x.ControlStatusDescription).HasMaxLength(300);
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.VentureRelationList).IsUnicode(false).HasMaxLength(300);
        builder.Property(x => x.ActionDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.Venture)
            .WithMany(x => x.VentureControls)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.VentureControlStatus)
            .WithMany(x => x.VentureControls)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureControlStatusId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.VentureControlType)
            .WithMany(x => x.VentureControls)
            .HasForeignKey(x => new { x.PositionGuid, x.VentureControlTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.FormDefinition)
            .WithMany(x => x.VentureControls)
            .HasForeignKey(x => new { x.PositionGuid, x.FormDefinitionId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
