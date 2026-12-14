using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvEffectsList;
public record DeleteEnvEffectsListDto(
    Guid Guid, long Revision) : ICommand;
