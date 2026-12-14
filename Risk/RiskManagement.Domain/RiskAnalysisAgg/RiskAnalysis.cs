using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using RiskManagement.Domain.RiskControlAgg;
using RiskManagement.Domain.RiskRecordAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskAnalysisAgg;

public class RiskAnalysis : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskAnalysis() { }

    public RiskAnalysis(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskAnalysis values)
    {
        Date = values.Date;
        Number = values.Number;
        RiskRecordId = values.RiskRecordId;
        ConsequenceId = values.ConsequenceId;
        ProbabilityId = values.ProbabilityId;
        ApproachIds = values.ApproachIds;
        ProcessStepId = values.ProcessStepId;
        ProcessPeriodId = values.ProcessPeriodId;
        Modified(creator);
    }

    public string? Date { get; set; }
    public string? Number { get; set; }
    public int? RiskRecordId { get; set; }
    public int? ConsequenceId { get; set; }
    public int? ProbabilityId { get; set; }
    public string? ApproachIds { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskRecord? RiskRecord { get; set; }
    public Consequence? Consequence { get; set; }
    public Probability? Probability { get; set; }
    public ProcessStep? ProcessStep { get; set; }
    public ProcessPeriod? ProcessPeriod { get; set; }
    public List<RiskAnalysisLog> RiskAnalysisLogs { get; set; } = [];
    public List<RiskControl> RiskControls { get; set; } = [];
}
