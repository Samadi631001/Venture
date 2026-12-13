namespace RiskManagement.Domain.StraImpactItemAgg;

public sealed class StraImpactItem : IPositionRecord
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int? Score { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
