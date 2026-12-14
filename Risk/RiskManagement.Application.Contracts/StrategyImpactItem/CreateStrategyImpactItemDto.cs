using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.StrategyImpactItem;

public class CreateStrategyImpactItemDto : ICommand
{
    [Required, MaxLength(50)]
    public string? Title { get; set; }
    public int? Score { get; set; }
}
