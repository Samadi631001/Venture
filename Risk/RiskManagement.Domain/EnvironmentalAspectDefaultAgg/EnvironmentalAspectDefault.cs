using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalAspectDefaultAgg;

public class EnvironmentalAspectDefault : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalAspectDefault() { }

    public EnvironmentalAspectDefault(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalAspectDefault values)
    {
        Value = values.Value;
        StartDate = values.StartDate;
        EndDate = values.EndDate;
        Series = values.Series;
        Modified(creator);
    }

    public double? Value { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public string? Series { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
