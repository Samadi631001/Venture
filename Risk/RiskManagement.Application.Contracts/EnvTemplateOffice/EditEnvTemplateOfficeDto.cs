using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateOffice;
public record EditEnvTemplateOfficeDto(
    Guid Guid,
    long Revision,
    [Required] short Ptype,
    [Required] Guid? UnitGuid) : ICommand;
