using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvActivity;
public record CreateEnvActivityDto(
    [Required, MaxLength(150)] string? Desc,
    bool? Exception,
    short? Ptype) : ICommand;
