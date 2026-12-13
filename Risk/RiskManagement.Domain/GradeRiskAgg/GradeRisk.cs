namespace RiskManagement.Domain.GradeRiskAgg;

public sealed class GradeRisk : IPositionRecord
{
    public int Id { get; set; }
    public int? ProbabilityFkey { get; set; }
    public int? ForceRiskFkey { get; set; }
    public int? ConsequenceFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
