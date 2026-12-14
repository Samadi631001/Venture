using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.RiskAssessmentFormAgg;
using RiskManagement.Domain.RiskConversionAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskIdentificationAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskHeaderAgg;

public class RiskHeader : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskHeader() { }

    public RiskHeader(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskHeader values)
    {
        Date = values.Date;
        Number = values.Number;
        ProcessStepId = values.ProcessStepId;
        ProcessPeriodId = values.ProcessPeriodId;
        RiskAssessmentFormId = values.RiskAssessmentFormId;
        ExternalFormHeaderId = values.ExternalFormHeaderId;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public string? Date { get; set; }
    public int? Number { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? RiskAssessmentFormId { get; set; }
    public int? ExternalFormHeaderId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public List<RiskIdentification> RiskIdentifications { get; set; } = [];
    public List<RiskDetail> RiskDetails { get; set; } = [];
    public ProcessStep? ProcessStep { get; set; }
    public ProcessPeriod? ProcessPeriod { get; set; }
    public RiskAssessmentForm? RiskAssessmentForm { get; set; }
    public List<RiskConversion> RiskConversions { get; set; } = [];
    public List<ControlHeader> ControlHeaders { get; set; } = [];
}
