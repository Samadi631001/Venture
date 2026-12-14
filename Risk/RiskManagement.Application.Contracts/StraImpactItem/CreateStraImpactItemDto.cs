using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.StraImpactItem;
public record CreateStraImpactItemDto(
    [Required, MaxLength(50)] string? Title,
    int? Score) : ICommand;
