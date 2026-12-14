namespace RiskManagement.Infrastructure.Query.Contracts.Impact;
public record ImpactDetailDto(int Id, Guid Guid, long Revision, string? Desc);
