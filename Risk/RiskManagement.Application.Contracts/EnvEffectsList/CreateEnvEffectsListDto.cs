using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvEffectsList;
public record CreateEnvEffectsListDto(
    int? TableValueFkey,
    int? EnvFeatureAndEffectsDtlFkey,
    short? Type) : ICommand;
