using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureControliStateAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureControliStateMapping : IEntityTypeConfiguration<VentureControliState>
{
    public void Configure(EntityTypeBuilder<VentureControliState> b)
    {
        b.ToTable("VentureControliState");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VentureControliState_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Description).HasColumnName("Description").HasMaxLength(50);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
