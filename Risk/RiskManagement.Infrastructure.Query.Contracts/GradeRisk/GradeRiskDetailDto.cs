namespace RiskManagement.Infrastructure.Query.Contracts.GradeRisk;
public record GradeRiskDetailDto(int Id, Guid Guid, long Revision, int? ProbabilityFkey, int? ForceRiskFkey, int? ConsequenceFkey);
