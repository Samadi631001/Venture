namespace RiskManagement.Infrastructure.Query.Contracts.AffectDomain;
public record AffectDomainListDto(int Id, Guid Guid, long Revision, string? Title, int? Score, short? VentureType);
