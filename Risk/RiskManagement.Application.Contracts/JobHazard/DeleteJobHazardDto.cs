using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazard;

public class DeleteJobHazardDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
