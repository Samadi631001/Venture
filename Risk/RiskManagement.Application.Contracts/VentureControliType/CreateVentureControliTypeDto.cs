using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControliType;
public record CreateVentureControliTypeDto(
    [Required, MaxLength(20)] string? VentureControliDesc) : ICommand;
