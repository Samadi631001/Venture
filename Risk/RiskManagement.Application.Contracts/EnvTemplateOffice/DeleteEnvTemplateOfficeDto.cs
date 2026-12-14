using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateOffice;
public record DeleteEnvTemplateOfficeDto(
    Guid Guid, long Revision) : ICommand;
