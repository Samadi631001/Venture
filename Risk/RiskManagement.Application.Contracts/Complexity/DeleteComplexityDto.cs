using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Complexity;

public class DeleteComplexityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
