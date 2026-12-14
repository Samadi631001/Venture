using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureStrategyImpact;

public class EditVentureStrategyImpactDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
    public int? VentureId { get; set; }
    [Required]
    public int? RiskStrategyId { get; set; }
    [Required]
    public int? StrategyImpactItemId { get; set; }
}
