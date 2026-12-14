using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureStrategyImpact;
public record EditVentureStrategyImpactDto(
    Guid Guid,
    long Revision,
    [Required] int? VentureId,
    [Required] int? StrategyId,
    [Required] int? ImpactItemId) : ICommand;
