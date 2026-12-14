using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureAgent;

public class CreateVentureAgentDto : ICommand
{
    [Required, MaxLength(1000)]
    public string? Description { get; set; }
    [Required]
    public int? VentureId { get; set; }
    public int? AgentRiskTypeInsideId { get; set; }
}
