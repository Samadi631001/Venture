using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalAspectAgg;

public class EnvironmentalAspect : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalAspect() { }

    public EnvironmentalAspect(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalAspect values)
    {
        Description = values.Description;
        ProcessType = values.ProcessType;
        Modified(creator);
    }

    public string? Description { get; set; }
    public short ProcessType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
