using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureColumnNameAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureColumnNameMapping : IEntityTypeConfiguration<VentureColumnName>
{
    public void Configure(EntityTypeBuilder<VentureColumnName> b)
    {
        b.ToTable("VentureColumnName");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(100);
        b.Property(x => x.TblFormsId).HasColumnName("TblFormsId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.FormDefinitionAgg.FormDefinition>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.TblFormsId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
