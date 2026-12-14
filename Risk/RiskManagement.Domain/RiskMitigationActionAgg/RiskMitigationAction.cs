using RiskManagement.Domain.RiskDetailAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskMitigationActionAgg;

public class RiskMitigationAction : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskMitigationAction() { }

    public RiskMitigationAction(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskMitigationAction values)
    {
        Description = values.Description;
        RiskDetailId = values.RiskDetailId;
        State = values.State;
        Modified(creator);
    }

    public string? Description { get; set; }
    public int? RiskDetailId { get; set; }
    public short? State { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskDetail? RiskDetail { get; set; }
}
