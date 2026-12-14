using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponse;
public record EditVentureResponseDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? ResponseDesc,
    short? ResponseType) : ICommand;
