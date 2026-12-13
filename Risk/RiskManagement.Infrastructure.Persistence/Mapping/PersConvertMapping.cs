using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.PersConvertAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class PersConvertMapping : IEntityTypeConfiguration<PersConvert>
{
    public void Configure(EntityTypeBuilder<PersConvert> b)
    {
        b.ToTable("PersConvert", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.PersOldNo).HasColumnName("PersOld_No");
        b.Property(x => x.PersNewNo).HasColumnName("PersNew_No");
    }
}
