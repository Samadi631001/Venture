namespace RiskManagement.Infrastructure.Query.Contracts.QFeatureEffects;
public record QFeatureEffectsDetailDto(int Id, Guid Guid, long Revision, int? ParameterFeatureEffectsId, int? ParameterQtyFeatureEffectsId, int? EnvFeatureAndEffectsDtlId, double? Amount, string? ParameterFeatureEffectsGuid);
