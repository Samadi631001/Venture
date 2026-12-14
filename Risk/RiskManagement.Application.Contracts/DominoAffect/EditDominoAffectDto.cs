using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DominoAffect;
public record EditDominoAffectDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? Title,
    int? Score,
    short? VentureType) : ICommand;
