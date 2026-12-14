using RiskManagement.Domain.RiskSeverityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ApproachAgg;

public class Approach : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Approach() { }

    public Approach(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Approach values)
    {
        Description = values.Description;
        ProcessType = values.ProcessType;
        Modified(creator);
    }

    public string? Description { get; set; }
    public short? ProcessType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<RiskSeverity> RiskSeverities { get; set; } = [];
}
