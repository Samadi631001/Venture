namespace RiskManagement.Domain.EnvFeatureDefaultAgg;

public sealed class EnvFeatureDefault : IPositionRecord
{
    public int Id { get; set; }
    public double? Value { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public string? Series { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
