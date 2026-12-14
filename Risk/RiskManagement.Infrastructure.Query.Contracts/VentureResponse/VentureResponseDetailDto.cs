namespace RiskManagement.Infrastructure.Query.Contracts.VentureResponse;
public record VentureResponseDetailDto(int Id, Guid Guid, long Revision, string? ResponseDesc, short? ResponseType);
