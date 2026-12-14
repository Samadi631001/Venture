using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.QFeatureEffects;
public record EditQFeatureEffectsDto(
    Guid Guid,
    long Revision,
    int? ParameterFeatureEffectsId,
    int? ParameterQtyFeatureEffectsId,
    int? EnvFeatureAndEffectsDtlId,
    double? Amount,
    [MaxLength(50)] string? ParameterFeatureEffectsGuid) : ICommand;
