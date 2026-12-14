using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.StrategyImpactItem;

public class DeleteStrategyImpactItemDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
