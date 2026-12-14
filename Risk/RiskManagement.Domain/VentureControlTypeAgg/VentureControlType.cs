using RiskManagement.Domain.VentureControlAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureControlTypeAgg;

public class VentureControlType : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureControlType() { }

    public VentureControlType(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureControlType values)
    {
        ControlDescription = values.ControlDescription;
        Modified(creator);
    }

    public string? ControlDescription { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureControl> VentureControls { get; set; } = [];
}
