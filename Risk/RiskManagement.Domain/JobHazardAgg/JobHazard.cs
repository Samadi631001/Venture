using RiskManagement.Domain.HazardTypeAgg;
using RiskManagement.Domain.JobHazardAnalysisAgg;
using RiskManagement.Domain.JobHazardFactorAgg;
using RiskManagement.Domain.JobHazardPeriodAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using Epc.Domain;

namespace RiskManagement.Domain.JobHazardAgg;

public class JobHazard : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public JobHazard() { }

    public JobHazard(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, JobHazard values)
    {
        CreationDate = values.CreationDate;
        Title = values.Title;
        HazardTypeId = values.HazardTypeId;
        FormNumber = values.FormNumber;
        FormDate = values.FormDate;
        ProcessPeriodId = values.ProcessPeriodId;
        ProcessStepId = values.ProcessStepId;
        NormalType = values.NormalType;
        SendType = values.SendType;
        JobHazardPeriodId = values.JobHazardPeriodId;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public string? CreationDate { get; set; }
    public string? Title { get; set; }
    public int? HazardTypeId { get; set; }
    public int? FormNumber { get; set; }
    public string? FormDate { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? ProcessStepId { get; set; }
    public short? NormalType { get; set; }
    public short? SendType { get; set; }
    public int? JobHazardPeriodId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public HazardType? HazardType { get; set; }
    public ProcessPeriod? ProcessPeriod { get; set; }
    public ProcessStep? ProcessStep { get; set; }
    public JobHazardPeriod? JobHazardPeriod { get; set; }
    public List<JobHazardAnalysis> JobHazardAnalyses { get; set; } = [];
    public List<JobHazardFactor> JobHazardFactors { get; set; } = [];
    public List<VentureControlAgg.VentureControl> VentureControls { get; set; } = [];
}
