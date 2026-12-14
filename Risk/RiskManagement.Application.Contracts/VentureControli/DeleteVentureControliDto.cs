using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControli;
public record DeleteVentureControliDto(
    Guid Guid, long Revision) : ICommand;
