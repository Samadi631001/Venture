using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DominoAffect;
public record CreateDominoAffectDto(
    [Required, MaxLength(100)] string? Title,
    int? Score,
    short? VentureType) : ICommand;
