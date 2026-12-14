using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ImpactAgg;

public class Impact : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Impact() { }

    public Impact(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Impact values)
    {
        Description = values.Description;
        Modified(creator);
    }

    public string? Description { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public List<Venture> Ventures { get; set; } = [];
}
