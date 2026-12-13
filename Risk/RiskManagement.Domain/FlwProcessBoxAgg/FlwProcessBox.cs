namespace RiskManagement.Domain.FlwProcessBoxAgg;

public sealed class FlwProcessBox : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc1 { get; set; }
    public string? Desc2 { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
