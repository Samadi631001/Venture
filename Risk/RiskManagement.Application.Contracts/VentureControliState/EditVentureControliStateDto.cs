using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControliState;
public record EditVentureControliStateDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Description) : ICommand;
