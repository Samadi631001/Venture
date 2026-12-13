namespace RiskManagement.Domain.RiskActionsAgg;

public sealed class RiskActions : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public int? RiskDtlFkey { get; set; }
    public short? State { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
