using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ProcessStep;

public class DeleteProcessStepDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
