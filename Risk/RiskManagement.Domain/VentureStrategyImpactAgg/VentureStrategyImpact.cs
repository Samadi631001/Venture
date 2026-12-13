namespace RiskManagement.Domain.VentureStrategyImpactAgg;

public sealed class VentureStrategyImpact : IPositionRecord
{
    public int Id { get; set; }
    public int? VentureId { get; set; }
    public int? StrategyId { get; set; }
    public int? ImpactItemId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
