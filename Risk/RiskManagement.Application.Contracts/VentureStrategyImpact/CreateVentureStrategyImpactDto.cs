using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureStrategyImpact;
public record CreateVentureStrategyImpactDto(
    [Required] int? VentureId,
    [Required] int? StrategyId,
    [Required] int? ImpactItemId) : ICommand;
