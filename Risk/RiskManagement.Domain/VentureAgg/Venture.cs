using RiskManagement.Domain.ImpactAgg;
using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.VentureAgentAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureControlAgg;
using RiskManagement.Domain.VentureMergeAgg;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.VenturePositiveFactorAgg;
using RiskManagement.Domain.VentureResponseAgg;
using RiskManagement.Domain.VentureStrategyImpactAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureAgg;

public class Venture : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Venture() { }

    public Venture(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Venture values)
    {
        InternalRiskTypeId = values.InternalRiskTypeId;
        FormNumber = values.FormNumber;
        VentureType = values.VentureType;
        Description = values.Description;
        VentureIdentity = values.VentureIdentity;
        CreationDate = values.CreationDate;
        DateWrite = values.DateWrite;
        ProcessStepId = values.ProcessStepId;
        ProcessPeriodId = values.ProcessPeriodId;
        ImpactId = values.ImpactId;
        SendType = values.SendType;
        PeriodId = values.PeriodId;
        VentureResponseId = values.VentureResponseId;
        TopReport = values.TopReport;
        ManageChangeNo = values.ManageChangeNo;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public int? InternalRiskTypeId { get; set; }
    public string? FormNumber { get; set; }
    public short? VentureType { get; set; }
    public string? Description { get; set; }
    public int? VentureIdentity { get; set; }
    public string? CreationDate { get; set; }
    public string? DateWrite { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? ImpactId { get; set; }
    public short? SendType { get; set; }
    public int? PeriodId { get; set; }
    public int? VentureResponseId { get; set; }
    public int? TopReport { get; set; }
    public string? ManageChangeNo { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public InternalRiskType? InternalRiskType { get; set; }
    public ProcessStep? ProcessStep { get; set; }
    public ProcessPeriod? ProcessPeriod { get; set; }
    public Impact? Impact { get; set; }
    public VenturePeriod? Period { get; set; }
    public VentureResponse? VentureResponse { get; set; }
    public List<VentureControl> VentureControls { get; set; } = [];
    public List<VentureMerge> VentureMergesByRelated { get; set; } = [];
    public List<VentureMerge> VentureMergesByVenture { get; set; } = [];
    public List<VentureStrategyImpact> VentureStrategyImpacts { get; set; } = [];
    public List<VentureAgent> VentureAgents { get; set; } = [];
    public List<VenturePositiveFactor> VenturePositiveFactors { get; set; } = [];
}
