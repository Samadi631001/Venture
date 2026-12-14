using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureResponsibilityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureResponsibilityMapping : IEntityTypeConfiguration<VentureResponsibility>
{
    public void Configure(EntityTypeBuilder<VentureResponsibility> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
