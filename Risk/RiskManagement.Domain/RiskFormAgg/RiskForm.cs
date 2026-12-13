namespace RiskManagement.Domain.RiskFormAgg;

public sealed class RiskForm : IPositionRecord
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
