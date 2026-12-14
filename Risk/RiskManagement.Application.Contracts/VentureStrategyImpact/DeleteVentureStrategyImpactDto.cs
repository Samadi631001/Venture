using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureStrategyImpact;
public record DeleteVentureStrategyImpactDto(
    Guid Guid, long Revision) : ICommand;
