namespace RiskManagement.Domain.ParameterFeatureEffectsAgg;

public sealed class ParameterFeatureEffects : IPositionRecord
{
    public int Id { get; set; }
    public int? Parent { get; set; }
    public int? LevelNo { get; set; }
    public int? Code { get; set; }
    public bool? IsLastLevel { get; set; }
    public string? Title { get; set; }
    public double? Score { get; set; }
    public string? TotalCode { get; set; }
    public string? PollutantTitle { get; set; }
    public string? MeasuringUnit { get; set; }
    public string? AcceptableLimit { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
