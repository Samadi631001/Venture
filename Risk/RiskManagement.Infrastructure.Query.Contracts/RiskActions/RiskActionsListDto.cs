namespace RiskManagement.Infrastructure.Query.Contracts.RiskActions;
public record RiskActionsListDto(int Id, Guid Guid, long Revision, string? Desc, int? RiskDtlFkey, short? State);
