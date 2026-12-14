using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Consequence;

public class DeleteConsequenceDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
