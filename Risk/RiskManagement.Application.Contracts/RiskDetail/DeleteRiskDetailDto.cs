using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskDetail;

public class DeleteRiskDetailDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
