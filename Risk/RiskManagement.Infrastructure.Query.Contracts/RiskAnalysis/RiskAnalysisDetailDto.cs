namespace RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;
public record RiskAnalysisDetailDto(int Id, Guid Guid, long Revision, string? Date, string? No, int? RiskMainFkey, int? ConsequenceFkey, int? ProbabilityFkey, string? ApproachListFkey, int? FlwProcessBoxFkey, int? ProcessDorehHdrFkey);
