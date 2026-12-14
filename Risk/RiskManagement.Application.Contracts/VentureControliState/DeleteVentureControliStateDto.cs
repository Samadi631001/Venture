using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControliState;
public record DeleteVentureControliStateDto(
    Guid Guid, long Revision) : ICommand;
