namespace RiskManagement.Infrastructure.Query.Contracts.Durance;
public record DuranceDetailDto(int Id, Guid Guid, long Revision, string? DuranceDesc, int? DuranceNo, short? VentureType);
