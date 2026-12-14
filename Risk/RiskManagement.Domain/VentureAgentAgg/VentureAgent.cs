using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.VentureAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureAgentAgg;

public class VentureAgent : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureAgent() { }

    public VentureAgent(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureAgent values)
    {
        Description = values.Description;
        VentureId = values.VentureId;
        AgentRiskTypeInsideId = values.AgentRiskTypeInsideId;
        Modified(creator);
    }

    public string? Description { get; set; }
    public int? VentureId { get; set; }
    public int? AgentRiskTypeInsideId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Venture? Venture { get; set; }
    public InternalRiskType? AgentRiskTypeInside { get; set; }
}
