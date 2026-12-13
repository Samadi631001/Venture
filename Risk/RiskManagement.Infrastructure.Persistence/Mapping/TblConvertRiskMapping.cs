using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.TblConvertRiskAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class TblConvertRiskMapping : IEntityTypeConfiguration<TblConvertRisk>
{
    public void Configure(EntityTypeBuilder<TblConvertRisk> b)
    {
        b.ToTable("TblConvertRisk");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("TblConvertRisk_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Type).HasColumnName("Type").HasMaxLength(300);
        b.Property(x => x.Description).HasColumnName("Description");
        b.Property(x => x.Probability).HasColumnName("Probability").IsUnicode(false).HasMaxLength(2);
        b.Property(x => x.Consequence).HasColumnName("Consequence").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.RiskActions).HasColumnName("RiskActions").HasMaxLength(1000);
        b.Property(x => x.RiskHdrFkey).HasColumnName("RiskHdr_Fkey");
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.Comment).HasColumnName("Comment");
        b.Property(x => x.RiskActionsPerior).HasColumnName("RiskActionsPerior");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskHeaderAgg.RiskHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
