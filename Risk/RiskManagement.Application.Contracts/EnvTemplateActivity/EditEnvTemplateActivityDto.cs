using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateActivity;
public record EditEnvTemplateActivityDto(
    Guid Guid,
    long Revision,
    int? EnvActivityFkey,
    int? EnvTemplateOfficeFkey,
    Guid? UnitGuid) : ICommand;
