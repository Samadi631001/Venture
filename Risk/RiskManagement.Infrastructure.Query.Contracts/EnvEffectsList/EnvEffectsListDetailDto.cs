namespace RiskManagement.Infrastructure.Query.Contracts.EnvEffectsList;
public record EnvEffectsListDetailDto(int Id, Guid Guid, long Revision, int? TableValueFkey, int? EnvFeatureAndEffectsDtlFkey, short? Type);
