using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ImpactScopeAgg;

public class ImpactScope : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public ImpactScope() { }

    public ImpactScope(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, ImpactScope values)
    {
        Title = values.Title;
        Score = values.Score;
        VentureType = values.VentureType;
        Modified(creator);
    }

    public string? Title { get; set; }
    public int? Score { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
}
