using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ProcessStepAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class ProcessStepMapping : IEntityTypeConfiguration<ProcessStep>
{
    public void Configure(EntityTypeBuilder<ProcessStep> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.FirstDescription).HasMaxLength(50);
        builder.Property(x => x.SecondDescription).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
