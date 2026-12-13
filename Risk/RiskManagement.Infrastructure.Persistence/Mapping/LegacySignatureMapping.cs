using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacySignatureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacySignatureMapping : IEntityTypeConfiguration<LegacySignature>
{
    public void Configure(EntityTypeBuilder<LegacySignature> b)
    {
        b.ToTable("Signature", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("PK_Signature").ValueGeneratedOnAdd();
        b.Property(x => x.FKPersNov).HasColumnName("FK_PersNov");
        b.Property(x => x.Picture).HasColumnName("Picture");
        b.Property(x => x.Picture2).HasColumnName("Picture2");
        b.Property(x => x.FkIDPerson).HasColumnName("Fk_IDPerson");
    }
}
