using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateOffice;
public record CreateEnvTemplateOfficeDto(
    [Required] short Ptype,
    [Required] Guid? UnitGuid) : ICommand;
