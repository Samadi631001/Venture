namespace RiskManagement.Domain.RiskTypeInsideAgg;

public sealed class RiskTypeInside : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public short? Type { get; set; }
    public string? RiskGroupName { get; set; }
    public string? Comment1 { get; set; }
    public string? Comment2 { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
