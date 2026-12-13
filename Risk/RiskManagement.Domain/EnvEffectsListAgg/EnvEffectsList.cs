namespace RiskManagement.Domain.EnvEffectsListAgg;

public sealed class EnvEffectsList : IPositionRecord
{
    public int Id { get; set; }
    public int? TableValueFkey { get; set; }
    public int? EnvFeatureAndEffectsDtlFkey { get; set; }
    public short? Type { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
