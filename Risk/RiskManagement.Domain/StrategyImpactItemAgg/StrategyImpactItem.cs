using RiskManagement.Domain.VentureStrategyImpactAgg;
using Epc.Domain;

namespace RiskManagement.Domain.StrategyImpactItemAgg;

public class StrategyImpactItem : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public StrategyImpactItem() { }

    public StrategyImpactItem(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, StrategyImpactItem values)
    {
        Title = values.Title;
        Score = values.Score;
        Modified(creator);
    }

    public string? Title { get; set; }
    public int? Score { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureStrategyImpact> VentureStrategyImpacts { get; set; } = [];
}
