using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.RiskSeverityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskGradeAgg;

public class RiskGrade : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskGrade() { }

    public RiskGrade(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskGrade values)
    {
        ProbabilityId = values.ProbabilityId;
        RiskSeverityId = values.RiskSeverityId;
        ConsequenceId = values.ConsequenceId;
        Modified(creator);
    }

    public int? ProbabilityId { get; set; }
    public int? RiskSeverityId { get; set; }
    public int? ConsequenceId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Probability? Probability { get; set; }
    public RiskSeverity? RiskSeverity { get; set; }
    public Consequence? Consequence { get; set; }
}
