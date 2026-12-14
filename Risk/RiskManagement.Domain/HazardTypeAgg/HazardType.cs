using RiskManagement.Domain.JobHazardAgg;
using Epc.Domain;

namespace RiskManagement.Domain.HazardTypeAgg;

public class HazardType : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public HazardType() { }

    public HazardType(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, HazardType values)
    {
        Title = values.Title;
        Modified(creator);
    }

    public string? Title { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<JobHazard> JobHazards { get; set; } = [];
}
