namespace RiskManagement.Infrastructure.Query.Contracts.Imediacy;
public record ImediacyListDto(int Id, Guid Guid, long Revision, string? ImediacyDesc, int? ImediacyNo, short? VentureType);
