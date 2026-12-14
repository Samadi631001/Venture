using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvEffectsList;
public record EditEnvEffectsListDto(
    Guid Guid,
    long Revision,
    int? TableValueFkey,
    int? EnvFeatureAndEffectsDtlFkey,
    short? Type) : ICommand;
