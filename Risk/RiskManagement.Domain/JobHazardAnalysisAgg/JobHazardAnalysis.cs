using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.JobHazardPeriodAgg;
using RiskManagement.Domain.VentureProbabilityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.JobHazardAnalysisAgg;

public class JobHazardAnalysis : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public JobHazardAnalysis() { }

    public JobHazardAnalysis(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, JobHazardAnalysis values)
    {
        JobHazardId = values.JobHazardId;
        VentureProbabilityId = values.VentureProbabilityId;
        IntensityId = values.IntensityId;
        CreationDate = values.CreationDate;
        JobHazardPeriodId = values.JobHazardPeriodId;
        SendType = values.SendType;
        Modified(creator);
    }

    public int? JobHazardId { get; set; }
    public int? VentureProbabilityId { get; set; }
    public int? IntensityId { get; set; }
    public string? CreationDate { get; set; }
    public int? JobHazardPeriodId { get; set; }
    public short? SendType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public JobHazard? JobHazard { get; set; }
    public VentureProbability? VentureProbability { get; set; }
    public Intensity? Intensity { get; set; }
    public JobHazardPeriod? JobHazardPeriod { get; set; }
}
