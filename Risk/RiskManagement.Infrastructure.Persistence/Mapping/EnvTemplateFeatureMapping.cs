using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvTemplateFeatureAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvTemplateFeatureMapping : IEntityTypeConfiguration<EnvTemplateFeature>
{
    public void Configure(EntityTypeBuilder<EnvTemplateFeature> b)
    {
        b.ToTable("EnvTemplateFeature");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvTemplateFeature_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.TableFkey).HasColumnName("Table_Fkey");
        b.Property(x => x.EnvTemplateActivityFkey).HasColumnName("EnvTemplateActivity_Fkey");
        b.Property(x => x.PType).HasColumnName("EnvTemplateFeature_pType");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.EnvTemplateActivityAgg.EnvTemplateActivity>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.EnvTemplateActivityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
