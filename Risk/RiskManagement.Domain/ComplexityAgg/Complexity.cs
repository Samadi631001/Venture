using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ComplexityAgg;

public class Complexity : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Complexity() { }

    public Complexity(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Complexity values)
    {
        ComplexityDescription = values.ComplexityDescription;
        ComplexityNumber = values.ComplexityNumber;
        Modified(creator);
    }

    public string? ComplexityDescription { get; set; }
    public int? ComplexityNumber { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
}
