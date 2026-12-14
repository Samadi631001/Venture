using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.FormDefinition;

public class DeleteFormDefinitionDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
