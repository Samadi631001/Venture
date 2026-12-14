using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskConversionAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class RiskConversionMapping : IEntityTypeConfiguration<RiskConversion>
{
    public void Configure(EntityTypeBuilder<RiskConversion> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Type).HasMaxLength(300);
        builder.Property(x => x.Probability).IsUnicode(false).HasMaxLength(2);
        builder.Property(x => x.Consequence).IsUnicode(false).HasMaxLength(10);
        builder.Property(x => x.MitigationActions).HasMaxLength(1000);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.RiskHeader)
            .WithMany(x => x.RiskConversions)
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHeaderId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
