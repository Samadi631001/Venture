using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ComplexityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ComplexityMapping : IEntityTypeConfiguration<Complexity>
{
    public void Configure(EntityTypeBuilder<Complexity> b)
    {
        b.ToTable("Complexity");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Complexity_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.ComplexityDesc).HasColumnName("ComplexityDesc").HasMaxLength(100);
        b.Property(x => x.ComplexityNo).HasColumnName("ComplexityNo");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
