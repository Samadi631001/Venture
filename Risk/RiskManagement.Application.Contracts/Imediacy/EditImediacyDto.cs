using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Imediacy;
public record EditImediacyDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? ImediacyDesc,
    int? ImediacyNo,
    short? VentureType) : ICommand;
