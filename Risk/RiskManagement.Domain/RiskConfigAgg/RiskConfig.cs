namespace RiskManagement.Domain.RiskConfigAgg;

public sealed class RiskConfig : IPositionRecord
{
    public int Id { get; set; }
    public string? AdminParam { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
