using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JobHazardsAgentAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class JobHazardsAgentMapping : IEntityTypeConfiguration<JobHazardsAgent>
{
    public void Configure(EntityTypeBuilder<JobHazardsAgent> b)
    {
        b.ToTable("JobHazardsAgent");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(1000);
        b.Property(x => x.JobHazardsHdrId).HasColumnName("JobHazardsHdrId");
        b.Property(x => x.Model).HasColumnName("Model");
        b.Property(x => x.Creator).HasColumnName("Creator");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.JobHazardsHeaderAgg.JobHazardsHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.JobHazardsHdrId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
