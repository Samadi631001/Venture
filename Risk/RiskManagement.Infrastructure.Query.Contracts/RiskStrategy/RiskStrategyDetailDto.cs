namespace RiskManagement.Infrastructure.Query.Contracts.RiskStrategy;

public class RiskStrategyDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? LatinName { get; set; }
    public string? Title { get; set; }
    public int? QSPMScore { get; set; }
}
