using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureProbabilityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureProbabilityMapping : IEntityTypeConfiguration<VentureProbability>
{
    public void Configure(EntityTypeBuilder<VentureProbability> b)
    {
        b.ToTable("Tbl_Probability");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Probability_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.ProbabilityDesc).HasColumnName("ProbabilityDesc").HasMaxLength(100);
        b.Property(x => x.ProbabilityNo).HasColumnName("ProbabilityNo");
        b.Property(x => x.VentureColumnNameId).HasColumnName("VentureColumnNameId");
        b.Property(x => x.VentureType).HasColumnName("VentureType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureColumnNameAgg.VentureColumnName>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureColumnNameId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
