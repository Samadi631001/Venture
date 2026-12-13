using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Probability;
public record EditProbabilityDto(
    Guid Guid, long Revision,
    [Required, MaxLength(50)] string Title,
    [Required, StringLength(1, MinimumLength = 1)] string Abbreviation,
    [MaxLength(50)] string? LatinDesc,
    [MaxLength(200)] string? Comment) : ICommand;
