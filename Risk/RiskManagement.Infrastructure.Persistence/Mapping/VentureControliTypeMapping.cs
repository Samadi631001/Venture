using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureControliTypeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureControliTypeMapping : IEntityTypeConfiguration<VentureControliType>
{
    public void Configure(EntityTypeBuilder<VentureControliType> b)
    {
        b.ToTable("VentureControliType");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VentureControliType_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.VentureControliDesc).HasColumnName("VentureControli_Desc").HasMaxLength(20);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
