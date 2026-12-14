using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.FormDefinition;
public record EditFormDefinitionDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? Desc) : ICommand;
