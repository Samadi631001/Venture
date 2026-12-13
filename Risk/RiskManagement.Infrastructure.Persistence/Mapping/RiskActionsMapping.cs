using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskActionsAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskActionsMapping : IEntityTypeConfiguration<RiskActions>
{
    public void Configure(EntityTypeBuilder<RiskActions> b)
    {
        b.ToTable("RiskActions");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskActions_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("RiskActions_Desc").HasMaxLength(1000);
        b.Property(x => x.RiskDtlFkey).HasColumnName("RiskDtl_Fkey");
        b.Property(x => x.State).HasColumnName("RiskActions_State");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskDetailAgg.RiskDetail>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskDtlFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
