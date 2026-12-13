using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.ParameterFeatureEffectsAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class ParameterFeatureEffectsMapping : IEntityTypeConfiguration<ParameterFeatureEffects>
{
    public void Configure(EntityTypeBuilder<ParameterFeatureEffects> b)
    {
        b.ToTable("ParameterFeatureEffects");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        b.Property(x => x.Parent).HasColumnName("Parent");
        b.Property(x => x.LevelNo).HasColumnName("LevelNo");
        b.Property(x => x.Code).HasColumnName("Code");
        b.Property(x => x.IsLastLevel).HasColumnName("IsLastLevel");
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(100);
        b.Property(x => x.Score).HasColumnName("Score");
        b.Property(x => x.TotalCode).HasColumnName("TotalCode").IsUnicode(false).HasMaxLength(50);
        b.Property(x => x.PollutantTitle).HasColumnName("PollutantTitle").HasMaxLength(200);
        b.Property(x => x.MeasuringUnit).HasColumnName("MeasuringUnit").IsUnicode(false).HasMaxLength(25);
        b.Property(x => x.AcceptableLimit).HasColumnName("AcceptableLimit").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
