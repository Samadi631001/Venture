using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskDetailAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskDetailMapping : IEntityTypeConfiguration<RiskDetail>
{
    public void Configure(EntityTypeBuilder<RiskDetail> b)
    {
        b.ToTable("RiskDtl");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskDtl_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.RiskHdrFkey).HasColumnName("RiskHdr_Fkey");
        b.Property(x => x.Desc).HasColumnName("RiskDtl_Desc").HasMaxLength(200);
        b.Property(x => x.RiskTypeFkey).HasColumnName("RiskType_Fkey");
        b.Property(x => x.ConsequenceFkey).HasColumnName("Consequence_Fkey");
        b.Property(x => x.ProbabilityFkey).HasColumnName("Probability_Fkey");
        b.Property(x => x.FormOuterFkey).HasColumnName("FormOuter_Fkey");
        b.Property(x => x.AmelType).HasColumnName("RiskDtl_AmelType");
        b.Property(x => x.ApproachListFkey).HasColumnName("Approach_ListFkey").IsUnicode(false).HasMaxLength(100);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskHeaderAgg.RiskHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.RiskTypeAgg.RiskType>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskTypeFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ConsequenceAgg.Consequence>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ConsequenceFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ProbabilityAgg.Probability>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ProbabilityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
