using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.StrategyImpactItem;

public class EditStrategyImpactItemDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string? Title { get; set; }
    public int? Score { get; set; }
}
