using RiskManagement.Domain.VentureControlAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureControlStatusAgg;

public class VentureControlStatus : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureControlStatus() { }

    public VentureControlStatus(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureControlStatus values)
    {
        Description = values.Description;
        Modified(creator);
    }

    public string? Description { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureControl> VentureControls { get; set; } = [];
}
