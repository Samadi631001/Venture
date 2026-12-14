using RiskManagement.Domain.JobHazardAgg;
using Epc.Domain;

namespace RiskManagement.Domain.JobHazardFactorAgg;

public class JobHazardFactor : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public JobHazardFactor() { }

    public JobHazardFactor(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, JobHazardFactor values)
    {
        Title = values.Title;
        JobHazardId = values.JobHazardId;
        Model = values.Model;
        CreationDate = values.CreationDate;
        Modified(creator);
    }

    public string? Title { get; set; }
    public int? JobHazardId { get; set; }
    public short? Model { get; set; }
    public string? CreationDate { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public JobHazard? JobHazard { get; set; }
}
