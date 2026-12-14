using RiskManagement.Domain.RiskStrategyAgg;
using RiskManagement.Domain.StrategyImpactItemAgg;
using RiskManagement.Domain.VentureAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureStrategyImpactAgg;

public class VentureStrategyImpact : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureStrategyImpact() { }

    public VentureStrategyImpact(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureStrategyImpact values)
    {
        VentureId = values.VentureId;
        RiskStrategyId = values.RiskStrategyId;
        StrategyImpactItemId = values.StrategyImpactItemId;
        Modified(creator);
    }

    public int? VentureId { get; set; }
    public int? RiskStrategyId { get; set; }
    public int? StrategyImpactItemId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Venture? Venture { get; set; }
    public RiskStrategy? RiskStrategy { get; set; }
    public StrategyImpactItem? StrategyImpactItem { get; set; }
}
