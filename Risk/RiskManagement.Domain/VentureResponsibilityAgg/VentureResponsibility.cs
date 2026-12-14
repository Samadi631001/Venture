using RiskManagement.Domain.VentureResponsibleUnitAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureResponsibilityAgg;

public class VentureResponsibility : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureResponsibility() { }

    public VentureResponsibility(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureResponsibleUnit> VentureResponsibleUnits { get; set; } = [];
}
