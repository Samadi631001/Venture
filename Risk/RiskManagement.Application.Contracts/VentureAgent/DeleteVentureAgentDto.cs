using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureAgent;
public record DeleteVentureAgentDto(
    Guid Guid, long Revision) : ICommand;
