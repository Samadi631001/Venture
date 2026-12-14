using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvEffects;
public record CreateEnvEffectsDto(
    [Required, MaxLength(150)] string? Desc,
    short Ptype) : ICommand;
