namespace RiskManagement.Infrastructure.Query.Contracts.Complexity;
public record ComplexityDetailDto(int Id, Guid Guid, long Revision, string? ComplexityDesc, int? ComplexityNo);
