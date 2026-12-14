using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Duration;

public class DeleteDurationDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
