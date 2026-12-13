namespace RiskManagement.Domain.RiskAnalysisAgg;

public sealed class RiskAnalysis : IPositionRecord
{
    public int Id { get; set; }
    public string? Date { get; set; }
    public string? No { get; set; }
    public int? RiskMainFkey { get; set; }
    public int? ConsequenceFkey { get; set; }
    public int? ProbabilityFkey { get; set; }
    public string? ApproachListFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? ProcessDorehHdrFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
