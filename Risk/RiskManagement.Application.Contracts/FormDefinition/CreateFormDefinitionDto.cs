using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.FormDefinition;

public class CreateFormDefinitionDto : ICommand
{
    [Required, MaxLength(100)]
    public string? Description { get; set; }
}
