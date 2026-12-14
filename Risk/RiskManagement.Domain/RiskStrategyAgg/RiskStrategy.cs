using RiskManagement.Domain.VentureStrategyImpactAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskStrategyAgg;

public class RiskStrategy : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskStrategy() { }

    public RiskStrategy(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskStrategy values)
    {
        LatinName = values.LatinName;
        Title = values.Title;
        QSPMScore = values.QSPMScore;
        Modified(creator);
    }

    public string? LatinName { get; set; }
    public string? Title { get; set; }
    public int? QSPMScore { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureStrategyImpact> VentureStrategyImpacts { get; set; } = [];
}
