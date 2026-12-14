using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.WorkflowAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class WorkflowMapping : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> builder)
    {
        builder.Property(x => x.DocumentKind).HasMaxLength(40);
        builder.Property(x => x.Decision).HasMaxLength(24);
        builder.HasIndex(x => new { x.DocumentKind, x.DocumentGuid, x.Sequence }).IsUnique();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Date).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.Time).IsUnicode(false).IsFixedLength().HasMaxLength(8);
        builder.Property(x => x.Comment).HasMaxLength(500);
        builder.Property(x => x.ReceivedDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.ReceivedTime).IsUnicode(false).HasMaxLength(8);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.FormDefinition)
            .WithMany(x => x.Workflows)
            .HasForeignKey(x => new { x.PositionGuid, x.FormDefinitionId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.ProcessStep)
            .WithMany(x => x.Workflows)
            .HasForeignKey(x => new { x.PositionGuid, x.ProcessStepId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
