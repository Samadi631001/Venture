namespace RiskManagement.Infrastructure.Query.Contracts.EnvEffects;
public record EnvEffectsDetailDto(int Id, Guid Guid, long Revision, string? Desc, short Ptype);
