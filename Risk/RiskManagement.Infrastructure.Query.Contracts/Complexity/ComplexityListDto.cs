namespace RiskManagement.Infrastructure.Query.Contracts.Complexity;
public record ComplexityListDto(int Id, Guid Guid, long Revision, string? ComplexityDesc, int? ComplexityNo);
