using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvActivity;
public record EditEnvActivityDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(150)] string? Desc,
    bool? Exception,
    short? Ptype) : ICommand;
