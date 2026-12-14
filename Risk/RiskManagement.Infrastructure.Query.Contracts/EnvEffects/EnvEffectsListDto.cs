namespace RiskManagement.Infrastructure.Query.Contracts.EnvEffects;
public record EnvEffectsListDto(int Id, Guid Guid, long Revision, string? Desc, short Ptype);
