using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskFormAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskFormMapping : IEntityTypeConfiguration<RiskForm>
{
    public void Configure(EntityTypeBuilder<RiskForm> b)
    {
        b.ToTable("RiskForms");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("RiskForms_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Name).HasColumnName("RiskForms_Name").HasMaxLength(100);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
