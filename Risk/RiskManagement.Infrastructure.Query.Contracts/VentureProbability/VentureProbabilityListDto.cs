namespace RiskManagement.Infrastructure.Query.Contracts.VentureProbability;
public record VentureProbabilityListDto(int Id, Guid Guid, long Revision, string? ProbabilityDesc, int? ProbabilityNo, int? VentureColumnNameId, short? VentureType);
