using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvActivityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvActivityMapping : IEntityTypeConfiguration<EnvActivity>
{
    public void Configure(EntityTypeBuilder<EnvActivity> b)
    {
        b.ToTable("EnvActivity");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvActivity_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("EnvActivity_Desc").HasMaxLength(150);
        b.Property(x => x.Exception).HasColumnName("EnvActivity_Exception");
        b.Property(x => x.Ptype).HasColumnName("EnvActivity_Ptype");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
