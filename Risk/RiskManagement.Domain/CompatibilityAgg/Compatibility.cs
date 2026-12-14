using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureColumnAgg;
using Epc.Domain;

namespace RiskManagement.Domain.CompatibilityAgg;

public class Compatibility : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Compatibility() { }

    public Compatibility(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Compatibility values)
    {
        CompatibilityDescription = values.CompatibilityDescription;
        CompatibilityNumber = values.CompatibilityNumber;
        VentureColumnId = values.VentureColumnId;
        VentureType = values.VentureType;
        Modified(creator);
    }

    public string? CompatibilityDescription { get; set; }
    public int? CompatibilityNumber { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public VentureColumn? VentureColumn { get; set; }
}
