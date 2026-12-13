using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.BookInfoDtlAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class BookInfoDtlMapping : IEntityTypeConfiguration<BookInfoDtl>
{
    public void Configure(EntityTypeBuilder<BookInfoDtl> b)
    {
        b.ToTable("BookInfoDtl");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("BookInfoDtl_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.BookInfoHdrFkey).HasColumnName("BookInfoHdr_Fkey");
        b.Property(x => x.ChemicalFkey).HasColumnName("Chemical_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.BookInfoHdrAgg.BookInfoHdr>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.BookInfoHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.ChemicalAgg.Chemical>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.ChemicalFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
