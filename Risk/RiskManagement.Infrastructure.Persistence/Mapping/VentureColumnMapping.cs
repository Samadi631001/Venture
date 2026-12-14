using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureColumnAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class VentureColumnMapping : IEntityTypeConfiguration<VentureColumn>
{
    public void Configure(EntityTypeBuilder<VentureColumn> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Title).HasMaxLength(100);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.FormDefinition)
            .WithMany(x => x.VentureColumns)
            .HasForeignKey(x => new { x.PositionGuid, x.FormDefinitionId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
