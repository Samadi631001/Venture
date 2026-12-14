using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.UrgencyAgg;

public class Urgency : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Urgency() { }

    public Urgency(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Urgency values)
    {
        UrgencyDescription = values.UrgencyDescription;
        UrgencyNumber = values.UrgencyNumber;
        VentureType = values.VentureType;
        Modified(creator);
    }

    public string? UrgencyDescription { get; set; }
    public int? UrgencyNumber { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
}
