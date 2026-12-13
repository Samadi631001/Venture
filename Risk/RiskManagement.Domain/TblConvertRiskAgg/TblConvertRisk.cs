namespace RiskManagement.Domain.TblConvertRiskAgg;

public sealed class TblConvertRisk : IPositionRecord
{
    public int Id { get; set; }
    public string? Type { get; set; }
    public string? Description { get; set; }
    public string? Probability { get; set; }
    public string? Consequence { get; set; }
    public string? RiskActions { get; set; }
    public int? RiskHdrFkey { get; set; }
    public string? Comment { get; set; }
    public string? RiskActionsPerior { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
