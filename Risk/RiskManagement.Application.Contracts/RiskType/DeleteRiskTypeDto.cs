using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskType;

public class DeleteRiskTypeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
