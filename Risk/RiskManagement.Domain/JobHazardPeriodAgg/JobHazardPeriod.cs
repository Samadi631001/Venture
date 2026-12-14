using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.JobHazardAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.JobHazardPeriodAgg;

public class JobHazardPeriod : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public JobHazardPeriod() { }

    public JobHazardPeriod(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, JobHazardPeriod values)
    {
        StartDate = values.StartDate;
        EndDate = values.EndDate;
        ClosePeriod = values.ClosePeriod;
        PeriodDescription = values.PeriodDescription;
        IsVisible = values.IsVisible;
        JobHazardPeriodId = values.JobHazardPeriodId;
        Modified(creator);
    }

    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public bool? ClosePeriod { get; set; }
    public string? PeriodDescription { get; set; }
    public bool? IsVisible { get; set; }
    public int? JobHazardPeriodId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<JobHazard> JobHazards { get; set; } = [];
    public List<JobHazardAnalysis> JobHazardAnalyses { get; set; } = [];
}
