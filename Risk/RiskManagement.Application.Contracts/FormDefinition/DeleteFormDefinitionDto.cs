using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.FormDefinition;
public record DeleteFormDefinitionDto(
    Guid Guid, long Revision) : ICommand;
