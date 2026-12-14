using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskRecordAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskRecordMapping : IEntityTypeConfiguration<RiskRecord>
{
    public void Configure(EntityTypeBuilder<RiskRecord> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Date).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.GroupDescription).HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.FirstConsequence).HasMaxLength(200);
        builder.Property(x => x.SecondConsequence).HasMaxLength(200);
        builder.Property(x => x.ThirdConsequence).HasMaxLength(200);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.RiskAssessmentForm)
            .WithMany(x => x.RiskRecords)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskAssessmentFormId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.InternalRiskType)
            .WithMany(x => x.RiskRecords)
            .HasForeignKey(x => new { x.PositionGuid, x.InternalRiskTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.RiskType)
            .WithMany(x => x.RiskRecords)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskTypeId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
