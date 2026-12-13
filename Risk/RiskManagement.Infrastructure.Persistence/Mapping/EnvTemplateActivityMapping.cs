using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvTemplateActivityAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvTemplateActivityMapping : IEntityTypeConfiguration<EnvTemplateActivity>
{
    public void Configure(EntityTypeBuilder<EnvTemplateActivity> b)
    {
        b.ToTable("EnvTemplateActivity");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvTemplateActivity_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.EnvActivityFkey).HasColumnName("EnvActivity_Fkey");
        b.Property(x => x.EnvTemplateOfficeFkey).HasColumnName("EnvTemplateOffice_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.EnvActivityAgg.EnvActivity>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.EnvActivityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.EnvTemplateOfficeAgg.EnvTemplateOffice>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.EnvTemplateOfficeFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
