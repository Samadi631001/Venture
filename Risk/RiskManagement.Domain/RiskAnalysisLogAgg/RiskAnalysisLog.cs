namespace RiskManagement.Domain.RiskAnalysisLogAgg;

public sealed class RiskAnalysisLog : IPositionRecord
{
    public int Id { get; set; }
    public string? Date { get; set; }
    public int? RiskAnalizeFkey { get; set; }
    public int? RiskMainFkey { get; set; }
    public string? RiskAnalizeBeforeDate { get; set; }
    public int? ConsequenceBeforeFkey { get; set; }
    public int? ProbabilityBeforeFkey { get; set; }
    public string? ApproachBeforeListFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? ProcessDorehHdrFkey { get; set; }
    public string? RiskAnalizeAfterDate { get; set; }
    public int? ConsequenceAfterFkey { get; set; }
    public string? ApproachAfterListFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
