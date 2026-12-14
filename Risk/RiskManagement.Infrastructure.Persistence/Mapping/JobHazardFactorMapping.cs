using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardFactorAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class JobHazardFactorMapping : IEntityTypeConfiguration<JobHazardFactor>
{
    public void Configure(EntityTypeBuilder<JobHazardFactor> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Title).HasMaxLength(1000);
        builder.Property(x => x.CreationDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.JobHazard)
            .WithMany(x => x.JobHazardFactors)
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
