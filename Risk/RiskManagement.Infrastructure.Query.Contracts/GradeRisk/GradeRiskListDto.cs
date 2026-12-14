namespace RiskManagement.Infrastructure.Query.Contracts.GradeRisk;
public record GradeRiskListDto(int Id, Guid Guid, long Revision, int? ProbabilityFkey, int? ForceRiskFkey, int? ConsequenceFkey);
