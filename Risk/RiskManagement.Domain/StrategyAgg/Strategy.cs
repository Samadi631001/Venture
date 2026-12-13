namespace RiskManagement.Domain.StrategyAgg;

public sealed class Strategy : IPositionRecord
{
    public int Id { get; set; }
    public string? LatinName { get; set; }
    public string? Title { get; set; }
    public int? QSPMScore { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
