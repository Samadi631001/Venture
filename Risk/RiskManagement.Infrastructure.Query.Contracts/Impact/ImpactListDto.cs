namespace RiskManagement.Infrastructure.Query.Contracts.Impact;
public record ImpactListDto(int Id, Guid Guid, long Revision, string? Desc);
