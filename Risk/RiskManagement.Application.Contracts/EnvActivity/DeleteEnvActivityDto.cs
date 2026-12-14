using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvActivity;
public record DeleteEnvActivityDto(
    Guid Guid, long Revision) : ICommand;
