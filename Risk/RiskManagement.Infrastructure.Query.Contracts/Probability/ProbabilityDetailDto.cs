namespace RiskManagement.Infrastructure.Query.Contracts.Probability;

public class ProbabilityDetailDto
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string Title { get; set; } = null!;
    public string Abbreviation { get; set; } = null!;
    public string? LatinDesc { get; set; }
    public string? Comment { get; set; }
    public int IsActive { get; set; }
    public DateTime Created { get; set; }
}
