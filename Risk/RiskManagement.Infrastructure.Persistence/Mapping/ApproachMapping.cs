using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ApproachAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ApproachMapping : IEntityTypeConfiguration<Approach>
{
    public void Configure(EntityTypeBuilder<Approach> b)
    {
        b.ToTable("Approach");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Approach_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("Approach_Desc").HasMaxLength(50);
        b.Property(x => x.PType).HasColumnName("Approach_pType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
