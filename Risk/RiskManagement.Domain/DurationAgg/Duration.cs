using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.DurationAgg;

public class Duration : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Duration() { }

    public Duration(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Duration values)
    {
        DurationDescription = values.DurationDescription;
        DurationNumber = values.DurationNumber;
        VentureType = values.VentureType;
        Modified(creator);
    }

    public string? DurationDescription { get; set; }
    public int? DurationNumber { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
}
