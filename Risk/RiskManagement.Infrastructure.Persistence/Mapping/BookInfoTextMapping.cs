using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.BookInfoTextAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class BookInfoTextMapping : IEntityTypeConfiguration<BookInfoText>
{
    public void Configure(EntityTypeBuilder<BookInfoText> b)
    {
        b.ToTable("BookInfoText");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("BookInfoText_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.BookInfoDtlFkey).HasColumnName("BookInfoDtl_Fkey");
        b.Property(x => x.Desc).HasColumnName("BookInfoText_Desc");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.BookInfoDtlAgg.BookInfoDtl>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.BookInfoDtlFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
