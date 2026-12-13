using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ForceRiskAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ForceRiskMapping : IEntityTypeConfiguration<ForceRisk>
{
    public void Configure(EntityTypeBuilder<ForceRisk> b)
    {
        b.ToTable("ForceRisk");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ForceRisk_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("ForceRisk_Desc").HasMaxLength(50);
        b.Property(x => x.Abbreviation).HasColumnName("ForceRisk_Abbreviation").IsUnicode(false).HasMaxLength(2);
        b.Property(x => x.ApproachFkey).HasColumnName("Approach_Fkey");
        b.Property(x => x.IsFormIdentity).HasColumnName("ForceRisk_IsFormIdentity");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.ApproachAgg.Approach>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ApproachFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
