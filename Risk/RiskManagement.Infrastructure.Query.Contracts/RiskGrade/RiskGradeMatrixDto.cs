namespace RiskManagement.Infrastructure.Query.Contracts.RiskGrade;

public class RiskGradeMatrixDto
{
    public Guid Guid { get; set; }
    public Guid ProbabilityGuid { get; set; }
    public string Probability { get; set; } = null!;
    public Guid ConsequenceGuid { get; set; }
    public string Consequence { get; set; } = null!;
    public Guid RiskSeverityGuid { get; set; }
    public string? RiskSeverity { get; set; }
    public string? Abbreviation { get; set; }
}
