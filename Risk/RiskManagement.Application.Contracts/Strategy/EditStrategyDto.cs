using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Strategy;
public record EditStrategyDto(
    Guid Guid,
    long Revision,
    [MaxLength(4)] string? LatinName,
    [Required, MaxLength(70)] string? Title,
    int? QSPMScore) : ICommand;
