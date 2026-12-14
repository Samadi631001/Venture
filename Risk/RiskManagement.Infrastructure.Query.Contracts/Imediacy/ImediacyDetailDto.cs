namespace RiskManagement.Infrastructure.Query.Contracts.Imediacy;
public record ImediacyDetailDto(int Id, Guid Guid, long Revision, string? ImediacyDesc, int? ImediacyNo, short? VentureType);
