using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.FormDefinitionAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class FormDefinitionMapping : IEntityTypeConfiguration<FormDefinition>
{
    public void Configure(EntityTypeBuilder<FormDefinition> b)
    {
        b.ToTable("TblForms");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("TblForms_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("TblForms_Desc").HasMaxLength(100);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
