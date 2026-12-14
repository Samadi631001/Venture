using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateActivity;
public record CreateEnvTemplateActivityDto(
    int? EnvActivityFkey,
    int? EnvTemplateOfficeFkey,
    Guid? UnitGuid) : ICommand;
