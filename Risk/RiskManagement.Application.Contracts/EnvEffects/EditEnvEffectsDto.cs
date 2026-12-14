using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvEffects;
public record EditEnvEffectsDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(150)] string? Desc,
    short Ptype) : ICommand;
