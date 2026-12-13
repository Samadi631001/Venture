using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.DominoAffectAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class DominoAffectMapping : IEntityTypeConfiguration<DominoAffect>
{
    public void Configure(EntityTypeBuilder<DominoAffect> b)
    {
        b.ToTable("DominoAffect");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("DominoAffectId").ValueGeneratedOnAdd();
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(100);
        b.Property(x => x.Score).HasColumnName("Score");
        b.Property(x => x.VentureType).HasColumnName("VentureType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
