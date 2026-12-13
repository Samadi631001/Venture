using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ProcessDorehHdrAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ProcessDorehHdrMapping : IEntityTypeConfiguration<ProcessDorehHdr>
{
    public void Configure(EntityTypeBuilder<ProcessDorehHdr> b)
    {
        b.ToTable("ProcessDorehHdr");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ProcessDorehHdr_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("ProcessDorehHdr_Desc").HasMaxLength(100);
        b.Property(x => x.TblFormsFkey).HasColumnName("TblForms_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.FormDefinitionAgg.FormDefinition>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.TblFormsFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
