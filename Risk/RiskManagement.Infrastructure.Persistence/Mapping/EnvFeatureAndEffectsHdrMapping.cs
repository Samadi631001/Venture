using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvFeatureAndEffectsHdrMapping : IEntityTypeConfiguration<EnvFeatureAndEffectsHdr>
{
    public void Configure(EntityTypeBuilder<EnvFeatureAndEffectsHdr> b)
    {
        b.ToTable("EnvFeatureAndEffectsHdr");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvFeatureAndEffectsHdr_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Date).HasColumnName("EnvFeatureAndEffectsHdr_Date").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.Year).HasColumnName("EnvFeatureAndEffectsHdr_Year");
        b.Property(x => x.UserFkey).HasColumnName("User_Fkey");
        b.Property(x => x.ProcessLevelFkey).HasColumnName("ProcessLevel_Fkey");
        b.Property(x => x.OfficeFkey).HasColumnName("Office_Fkey");
        b.Property(x => x.Ptype).HasColumnName("EnvFeatureAndEffectsHdr_Ptype").HasDefaultValue((short)0);
        b.Property(x => x.TypeSend).HasColumnName("TypeSend");
        b.Property(x => x.FormNumber).HasColumnName("FormNumber").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
