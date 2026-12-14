using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControliType;
public record DeleteVentureControliTypeDto(
    Guid Guid, long Revision) : ICommand;
