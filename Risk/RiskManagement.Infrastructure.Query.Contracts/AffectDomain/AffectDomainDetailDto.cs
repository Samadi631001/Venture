namespace RiskManagement.Infrastructure.Query.Contracts.AffectDomain;
public record AffectDomainDetailDto(int Id, Guid Guid, long Revision, string? Title, int? Score, short? VentureType);
