using RiskManagement.Domain.RiskAssessmentFormAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskFormPermissionAgg;

public class RiskFormPermission : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskFormPermission() { }

    public RiskFormPermission(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskFormPermission values)
    {
        RiskAssessmentFormId = values.RiskAssessmentFormId;
        Modified(creator);
    }

    public int? RiskAssessmentFormId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskAssessmentForm? RiskAssessmentForm { get; set; }
}
