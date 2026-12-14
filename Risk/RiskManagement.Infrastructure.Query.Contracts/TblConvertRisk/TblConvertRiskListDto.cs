namespace RiskManagement.Infrastructure.Query.Contracts.TblConvertRisk;
public record TblConvertRiskListDto(int Id, Guid Guid, long Revision, string? Type, string? Description, string? Probability, string? Consequence, string? RiskActions, int? RiskHdrFkey, string? Comment, string? RiskActionsPerior);
