using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.IdentificationManagementCommentAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class IdentificationManagementCommentMapping : IEntityTypeConfiguration<IdentificationManagementComment>
{
    public void Configure(EntityTypeBuilder<IdentificationManagementComment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.RiskIdentification)
            .WithMany(x => x.IdentificationManagementComments)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskIdentificationId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
