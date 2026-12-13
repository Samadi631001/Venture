using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.RiskFormAccessAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class RiskFormAccessMapping : IEntityTypeConfiguration<RiskFormAccess>
{
    public void Configure(EntityTypeBuilder<RiskFormAccess> b)
    {
        b.ToTable("AccessRiskForms");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("AccessRiskForms_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.RiskFormsFkey).HasColumnName("RiskForms_Fkey");
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.RiskFormsFkey }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.RiskFormAgg.RiskForm>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.RiskFormsFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
