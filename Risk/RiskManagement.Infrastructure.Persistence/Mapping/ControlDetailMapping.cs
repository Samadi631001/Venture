using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ControlDetailAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class ControlDetailMapping : IEntityTypeConfiguration<ControlDetail>
{
    public void Configure(EntityTypeBuilder<ControlDetail> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.StartDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.EndDate).IsUnicode(false).IsFixedLength().HasMaxLength(10);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.Resources).HasMaxLength(1000);
        builder.Property(x => x.PositionGuid).IsConcurrencyToken();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => x.Guid).IsUnique();
        builder.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        builder.HasOne(x => x.ControlHeader)
            .WithMany(x => x.ControlDetails)
            .HasForeignKey(x => new { x.PositionGuid, x.ControlHeaderId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
