using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Probability;

public class DeleteProbabilityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
