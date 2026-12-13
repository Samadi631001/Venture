using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ExcelDominoAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ExcelDominoMapping : IEntityTypeConfiguration<ExcelDomino>
{
    public void Configure(EntityTypeBuilder<ExcelDomino> b)
    {
        b.ToTable("ExcelDomino", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.VentureAnalizePkey).HasColumnName("VentureAnalize_Pkey");
        b.Property(x => x.AffectDomainScore).HasColumnName("AffectDomainScore");
        b.Property(x => x.DominoAffectScore).HasColumnName("DominoAffectScore");
    }
}
