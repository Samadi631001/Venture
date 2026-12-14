namespace RiskManagement.Infrastructure.Query.Contracts.Compatibility;
public record CompatibilityListDto(int Id, Guid Guid, long Revision, string? CompatibilityDesc, int? CompatibilityNo, int? VentureColumnNameId, short? VentureType);
