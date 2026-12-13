using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvTemplateOfficeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvTemplateOfficeMapping : IEntityTypeConfiguration<EnvTemplateOffice>
{
    public void Configure(EntityTypeBuilder<EnvTemplateOffice> b)
    {
        b.ToTable("EnvTemplateOffice");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvTemplateOffice_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.OfficeFkey).HasColumnName("Office_Fkey");
        b.Property(x => x.Ptype).HasColumnName("EnvTemplateOffice_Ptype").HasDefaultValue((short)0);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
