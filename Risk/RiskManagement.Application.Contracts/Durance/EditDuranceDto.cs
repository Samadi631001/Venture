using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Durance;
public record EditDuranceDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? DuranceDesc,
    int? DuranceNo,
    short? VentureType) : ICommand;
