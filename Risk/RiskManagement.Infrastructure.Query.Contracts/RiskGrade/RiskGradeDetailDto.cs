namespace RiskManagement.Infrastructure.Query.Contracts.RiskGrade;

public class RiskGradeDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? ProbabilityId { get; set; }
    public int? RiskSeverityId { get; set; }
    public int? ConsequenceId { get; set; }
}
