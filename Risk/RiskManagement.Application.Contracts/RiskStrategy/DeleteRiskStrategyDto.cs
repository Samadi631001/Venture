using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskStrategy;

public class DeleteRiskStrategyDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
