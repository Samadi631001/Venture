using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateActivity;
public record DeleteEnvTemplateActivityDto(
    Guid Guid, long Revision) : ICommand;
