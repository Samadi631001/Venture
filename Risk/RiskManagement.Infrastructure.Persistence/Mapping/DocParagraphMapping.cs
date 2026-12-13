using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.DocParagraphAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class DocParagraphMapping : IEntityTypeConfiguration<DocParagraph>
{
    public void Configure(EntityTypeBuilder<DocParagraph> b)
    {
        b.ToTable("DocParagraph");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("DocParagraph_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("DocParagraph_Desc").HasMaxLength(100);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
