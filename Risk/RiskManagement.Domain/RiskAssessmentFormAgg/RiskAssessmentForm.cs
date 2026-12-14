using RiskManagement.Domain.RiskFormPermissionAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskRecordAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskAssessmentFormAgg;

public class RiskAssessmentForm : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskAssessmentForm() { }

    public RiskAssessmentForm(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskAssessmentForm values)
    {
        Name = values.Name;
        Modified(creator);
    }

    public string? Name { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<RiskRecord> RiskRecords { get; set; } = [];
    public List<RiskHeader> RiskHeaders { get; set; } = [];
    public List<RiskFormPermission> RiskFormPermissions { get; set; } = [];
}
