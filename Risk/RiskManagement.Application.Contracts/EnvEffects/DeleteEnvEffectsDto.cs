using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvEffects;
public record DeleteEnvEffectsDto(
    Guid Guid, long Revision) : ICommand;
