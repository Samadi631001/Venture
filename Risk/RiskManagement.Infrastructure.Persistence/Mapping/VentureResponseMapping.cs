using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureResponseAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureResponseMapping : IEntityTypeConfiguration<VentureResponse>
{
    public void Configure(EntityTypeBuilder<VentureResponse> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ResponseDescription).HasMaxLength(50);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
