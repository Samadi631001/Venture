using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using RiskManagement.Domain.RiskAssessmentFormAgg;
using RiskManagement.Domain.RiskControlAgg;
using RiskManagement.Domain.RiskTypeAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskRecordAgg;

public class RiskRecord : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskRecord() { }

    public RiskRecord(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskRecord values)
    {
        RiskAssessmentFormId = values.RiskAssessmentFormId;
        Date = values.Date;
        ProcessType = values.ProcessType;
        GroupDescription = values.GroupDescription;
        Description = values.Description;
        FirstConsequence = values.FirstConsequence;
        SecondConsequence = values.SecondConsequence;
        ThirdConsequence = values.ThirdConsequence;
        Comment = values.Comment;
        TimeRisk = values.TimeRisk;
        LocationType = values.LocationType;
        Identity = values.Identity;
        InternalRiskTypeId = values.InternalRiskTypeId;
        RiskTypeId = values.RiskTypeId;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public int? RiskAssessmentFormId { get; set; }
    public string? Date { get; set; }
    public short? ProcessType { get; set; }
    public string? GroupDescription { get; set; }
    public string? Description { get; set; }
    public string? FirstConsequence { get; set; }
    public string? SecondConsequence { get; set; }
    public string? ThirdConsequence { get; set; }
    public string? Comment { get; set; }
    public short? TimeRisk { get; set; }
    public short? LocationType { get; set; }
    public short? Identity { get; set; }
    public int? InternalRiskTypeId { get; set; }
    public int? RiskTypeId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public RiskAssessmentForm? RiskAssessmentForm { get; set; }
    public InternalRiskType? InternalRiskType { get; set; }
    public RiskType? RiskType { get; set; }
    public List<RiskAnalysis> RiskAnalyses { get; set; } = [];
    public List<RiskAnalysisLog> RiskAnalysisLogs { get; set; } = [];
    public List<RiskControl> RiskControls { get; set; } = [];
}
