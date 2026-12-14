using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskGradeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskGradeMapping : IEntityTypeConfiguration<RiskGrade>
{
    public void Configure(EntityTypeBuilder<RiskGrade> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.ProbabilityId, x.ConsequenceId }).IsUnique();
        builder.HasOne(x => x.Probability)
            .WithMany(x => x.RiskGrades)
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskSeverity)
            .WithMany(x => x.RiskGrades)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskSeverityId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Consequence)
            .WithMany(x => x.RiskGrades)
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
