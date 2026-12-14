using RiskManagement.Domain.ApproachAgg;
using RiskManagement.Domain.RiskGradeAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskSeverityAgg;

public class RiskSeverity : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskSeverity() { }

    public RiskSeverity(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskSeverity values)
    {
        Description = values.Description;
        Abbreviation = values.Abbreviation;
        ApproachId = values.ApproachId;
        IsFormIdentity = values.IsFormIdentity;
        Modified(creator);
    }

    public string? Description { get; set; }
    public string? Abbreviation { get; set; }
    public int? ApproachId { get; set; }
    public bool? IsFormIdentity { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Approach? Approach { get; set; }
    public List<RiskGrade> RiskGrades { get; set; } = [];
}
