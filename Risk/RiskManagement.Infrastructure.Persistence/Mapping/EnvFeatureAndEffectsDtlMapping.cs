using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class EnvFeatureAndEffectsDtlMapping : IEntityTypeConfiguration<EnvFeatureAndEffectsDtl>
{
    public void Configure(EntityTypeBuilder<EnvFeatureAndEffectsDtl> b)
    {
        b.ToTable("EnvFeatureAndEffectsDtl");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("EnvFeatureAndEffectsDtl_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.EnvFeatureAndEffectsHdrFkey).HasColumnName("EnvFeatureAndEffectsHdr_Fkey");
        b.Property(x => x.EnvActivityFkey).HasColumnName("EnvActivity_Fkey");
        b.Property(x => x.SFiziki).HasColumnName("S_Fiziki");
        b.Property(x => x.PhsicalId).HasColumnName("PhsicalId");
        b.Property(x => x.SEnteshar).HasColumnName("S_Enteshar");
        b.Property(x => x.DischargeId).HasColumnName("DischargeId");
        b.Property(x => x.SSami).HasColumnName("S_Sami");
        b.Property(x => x.TaxicId).HasColumnName("TaxicId");
        b.Property(x => x.SControl).HasColumnName("S_Control");
        b.Property(x => x.ControlId).HasColumnName("ControlId");
        b.Property(x => x.SDegree).HasColumnName("S_Degree");
        b.Property(x => x.DegreeId).HasColumnName("DegreeId");
        b.Property(x => x.SHasasiat).HasColumnName("S_Hasasiat");
        b.Property(x => x.SensitivityId).HasColumnName("SensitivityId");
        b.Property(x => x.SArzyabi).HasColumnName("S_Arzyabi");
        b.Property(x => x.LifeCycleId).HasColumnName("LifeCycleId");
        b.Property(x => x.SElzamat).HasColumnName("S_Elzamat");
        b.Property(x => x.LegalreqId).HasColumnName("LegalreqId");
        b.Property(x => x.STahlil).HasColumnName("S_Tahlil");
        b.Property(x => x.WastOfReqId).HasColumnName("WastOfReqId");
        b.Property(x => x.QQty).HasColumnName("Q_Qty");
        b.Property(x => x.PEhtemalVo).HasColumnName("P_EhtemalVo");
        b.Property(x => x.ProbabiliddadId).HasColumnName("ProbabiliddadId");
        b.Property(x => x.DAshkar).HasColumnName("D_Ashkar");
        b.Property(x => x.DetectabilityId).HasColumnName("DetectabilityId");
        b.Property(x => x.CFZaribControl).HasColumnName("CF_ZaribControl");
        b.Property(x => x.CoefficientId).HasColumnName("CoefficientId");
        b.Property(x => x.Actions).HasColumnName("Actions");
        b.Property(x => x.IsNormal).HasColumnName("IsNormal");
        b.Property(x => x.IsnotNormal).HasColumnName("IsnotNormal");
        b.Property(x => x.IsEmergency).HasColumnName("IsEmergency");
        b.Property(x => x.DangerType).HasColumnName("DangerType").HasMaxLength(50);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg.EnvFeatureAndEffectsHdr>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.EnvFeatureAndEffectsHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.EnvActivityAgg.EnvActivity>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.EnvActivityFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
