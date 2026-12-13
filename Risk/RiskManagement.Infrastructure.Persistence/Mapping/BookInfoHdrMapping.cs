using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.BookInfoHdrAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class BookInfoHdrMapping : IEntityTypeConfiguration<BookInfoHdr>
{
    public void Configure(EntityTypeBuilder<BookInfoHdr> b)
    {
        b.ToTable("BookInfoHdr");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("BookInfoHdr_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.DateEdit).HasColumnName("BookInfoHdr_DateEdit").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.Desc).HasColumnName("BookInfoHdr_Desc").HasMaxLength(100);
        b.Property(x => x.PreparatorFkey).HasColumnName("Preparator_Fkey");
        b.Property(x => x.ApprovedFkey).HasColumnName("Approved_Fkey");
        b.Property(x => x.AuthorizedFkey).HasColumnName("Authorized_Fkey");
        b.Property(x => x.Number).HasColumnName("BookInfoHdr_Number").IsUnicode(false).HasMaxLength(15);
        b.Property(x => x.Date).HasColumnName("BookInfoHdr_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.Iso).HasColumnName("BookInfoHdr_Iso").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
