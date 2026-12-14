namespace RiskManagement.Infrastructure.Query.Contracts.VentureResponse;
public record VentureResponseListDto(int Id, Guid Guid, long Revision, string? ResponseDesc, short? ResponseType);
