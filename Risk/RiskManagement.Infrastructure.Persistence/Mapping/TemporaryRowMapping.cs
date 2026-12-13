using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.TemporaryRowAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class TemporaryRowMapping : IEntityTypeConfiguration<TemporaryRow>
{
    public void Configure(EntityTypeBuilder<TemporaryRow> b)
    {
        b.ToTable("temp", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ArchiveRowId");
        b.Property(x => x.SourceId).HasColumnName("id");
        b.Property(x => x.Teamid).HasColumnName("teamid");
        b.Property(x => x.Userid).HasColumnName("userid");
        b.Property(x => x.Elementid).HasColumnName("elementid");
        b.Property(x => x.Phaseid).HasColumnName("phaseid");
        b.Property(x => x.Effort).HasColumnName("effort").HasPrecision(10, 5);
    }
}
