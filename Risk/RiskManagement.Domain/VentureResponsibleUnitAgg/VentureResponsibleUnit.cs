using RiskManagement.Domain.VentureResponsibilityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureResponsibleUnitAgg;

public class VentureResponsibleUnit : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureResponsibleUnit() { }

    public VentureResponsibleUnit(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureResponsibleUnit values)
    {
        VentureResponsibilityId = values.VentureResponsibilityId;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public int? VentureResponsibilityId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public VentureResponsibility? VentureResponsibility { get; set; }
}
