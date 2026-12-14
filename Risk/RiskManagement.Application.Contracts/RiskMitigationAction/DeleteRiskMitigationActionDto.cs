using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskMitigationAction;

public class DeleteRiskMitigationActionDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
