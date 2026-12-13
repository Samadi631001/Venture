using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.JySheetAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class JySheetMapping : IEntityTypeConfiguration<JySheet>
{
    public void Configure(EntityTypeBuilder<JySheet> b)
    {
        b.ToTable("JY$", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.TypID).HasColumnName("TypID");
        b.Property(x => x.TypDesc).HasColumnName("TypDesc").HasMaxLength(255);
        b.Property(x => x.Comment1).HasColumnName("Comment1").HasMaxLength(255);
        b.Property(x => x.Comment2).HasColumnName("Comment2").HasMaxLength(255);
    }
}
