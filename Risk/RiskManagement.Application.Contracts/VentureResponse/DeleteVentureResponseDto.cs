using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponse;
public record DeleteVentureResponseDto(
    Guid Guid, long Revision) : ICommand;
