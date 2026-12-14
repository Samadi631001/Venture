using RiskManagement.Domain.JobHazardAnalysisAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureColumnAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureProbabilityAgg;

public class VentureProbability : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureProbability() { }

    public VentureProbability(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureProbability values)
    {
        ProbabilityDescription = values.ProbabilityDescription;
        ProbabilityNumber = values.ProbabilityNumber;
        VentureColumnId = values.VentureColumnId;
        VentureType = values.VentureType;
        Modified(creator);
    }

    public string? ProbabilityDescription { get; set; }
    public int? ProbabilityNumber { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public VentureColumn? VentureColumn { get; set; }
    public List<JobHazardAnalysis> JobHazardAnalyses { get; set; } = [];
}
