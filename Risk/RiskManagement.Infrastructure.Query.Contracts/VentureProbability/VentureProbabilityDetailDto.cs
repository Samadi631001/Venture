namespace RiskManagement.Infrastructure.Query.Contracts.VentureProbability;
public record VentureProbabilityDetailDto(int Id, Guid Guid, long Revision, string? ProbabilityDesc, int? ProbabilityNo, int? VentureColumnNameId, short? VentureType);
