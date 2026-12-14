using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskIdentificationAgg;
using RiskManagement.Domain.RiskMitigationActionAgg;
using RiskManagement.Domain.RiskTypeAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskDetailAgg;

public class RiskDetail : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskDetail() { }

    public RiskDetail(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskDetail values)
    {
        RiskHeaderId = values.RiskHeaderId;
        Description = values.Description;
        RiskTypeId = values.RiskTypeId;
        ConsequenceId = values.ConsequenceId;
        ProbabilityId = values.ProbabilityId;
        ExternalFormId = values.ExternalFormId;
        AmelType = values.AmelType;
        ApproachIds = values.ApproachIds;
        Modified(creator);
    }

    public int? RiskHeaderId { get; set; }
    public string? Description { get; set; }
    public int? RiskTypeId { get; set; }
    public int? ConsequenceId { get; set; }
    public int? ProbabilityId { get; set; }
    public int? ExternalFormId { get; set; }
    public short? AmelType { get; set; }
    public string? ApproachIds { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<RiskIdentification> RiskIdentifications { get; set; } = [];
    public RiskHeader? RiskHeader { get; set; }
    public RiskType? RiskType { get; set; }
    public Consequence? Consequence { get; set; }
    public Probability? Probability { get; set; }
    public List<ControlHeader> ControlHeaders { get; set; } = [];
    public List<RiskMitigationAction> RiskMitigationActions { get; set; } = [];
}
