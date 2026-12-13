namespace RiskManagement.Domain.RiskDetailAgg;

public sealed class RiskDetail : IPositionRecord
{
    public int Id { get; set; }
    public int? RiskHdrFkey { get; set; }
    public string? Desc { get; set; }
    public int? RiskTypeFkey { get; set; }
    public int? ConsequenceFkey { get; set; }
    public int? ProbabilityFkey { get; set; }
    public int? FormOuterFkey { get; set; }
    public short? AmelType { get; set; }
    public string? ApproachListFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
