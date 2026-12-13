using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacyAccountAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacyAccountMapping : IEntityTypeConfiguration<LegacyAccount>
{
    public void Configure(EntityTypeBuilder<LegacyAccount> b)
    {
        b.ToTable("SYSTEM21", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("PKey").ValueGeneratedOnAdd();
        b.Property(x => x.GPFKey).HasColumnName("GP_FKey");
        b.Property(x => x.FkPersoneli).HasColumnName("Fk_Personeli");
        b.Property(x => x.UserName).HasColumnName("UserName").HasMaxLength(30).IsRequired();
        b.Property(x => x.GroupWorkId).HasColumnName("GroupWorkId");
        b.Property(x => x.GpAccessForm).HasColumnName("Gp_AccessForm").HasMaxLength(1000);
        b.Property(x => x.StrProcBoxPersen).HasColumnName("StrProcBoxPersen").HasMaxLength(500);
    }
}
