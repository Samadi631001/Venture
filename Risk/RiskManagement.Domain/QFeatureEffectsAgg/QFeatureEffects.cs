namespace RiskManagement.Domain.QFeatureEffectsAgg;

public sealed class QFeatureEffects : IPositionRecord
{
    public int Id { get; set; }
    public int? ParameterFeatureEffectsId { get; set; }
    public int? ParameterQtyFeatureEffectsId { get; set; }
    public int? EnvFeatureAndEffectsDtlId { get; set; }
    public double? Amount { get; set; }
    public string? ParameterFeatureEffectsGuid { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
