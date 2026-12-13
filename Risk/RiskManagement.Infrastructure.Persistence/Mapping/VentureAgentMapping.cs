using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureAgentAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureAgentMapping : IEntityTypeConfiguration<VentureAgent>
{
    public void Configure(EntityTypeBuilder<VentureAgent> b)
    {
        b.ToTable("VentureAgent");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VentureAgent_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("VentureAgent_Desc").HasMaxLength(1000);
        b.Property(x => x.VentureFkey).HasColumnName("Venture_Fkey");
        b.Property(x => x.AgentRiskTypeInsideId).HasColumnName("AgentRiskTypeInsideId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureAgg.Venture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskTypeInsideAgg.RiskTypeInside>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.AgentRiskTypeInsideId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
