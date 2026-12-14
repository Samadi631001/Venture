using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureAgent;
public record EditVentureAgentDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(1000)] string? Desc,
    [Required] int? VentureFkey,
    int? AgentRiskTypeInsideId) : ICommand;
