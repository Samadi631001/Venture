using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskFormPermissionAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskFormPermissionMapping : IEntityTypeConfiguration<RiskFormPermission>
{
    public void Configure(EntityTypeBuilder<RiskFormPermission> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.RiskAssessmentFormId }).IsUnique();
        builder.HasOne(x => x.RiskAssessmentForm)
            .WithMany(x => x.RiskFormPermissions)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskAssessmentFormId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
