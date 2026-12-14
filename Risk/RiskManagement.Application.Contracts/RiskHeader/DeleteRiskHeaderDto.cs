using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskHeader;

public class DeleteRiskHeaderDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
