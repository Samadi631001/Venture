using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Urgency;

public class DeleteUrgencyDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
