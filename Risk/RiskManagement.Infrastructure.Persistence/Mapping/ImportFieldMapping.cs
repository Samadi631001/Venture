using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ImportFieldAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class ImportFieldMapping : IEntityTypeConfiguration<ImportField>
{
    public void Configure(EntityTypeBuilder<ImportField> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.LName).IsUnicode(false).HasMaxLength(20);
        builder.Property(x => x.FName).HasMaxLength(50);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.ImportLayout)
            .WithMany(x => x.ImportFields)
            .HasForeignKey(x => new { x.PositionGuid, x.ImportLayoutId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
