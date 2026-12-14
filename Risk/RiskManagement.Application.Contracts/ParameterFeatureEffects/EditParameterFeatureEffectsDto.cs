using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ParameterFeatureEffects;
public record EditParameterFeatureEffectsDto(
    Guid Guid,
    long Revision,
    int? Parent,
    int? LevelNo,
    int? Code,
    bool? IsLastLevel,
    [MaxLength(100)] string? Title,
    double? Score,
    [MaxLength(50)] string? TotalCode,
    [MaxLength(200)] string? PollutantTitle,
    [MaxLength(25)] string? MeasuringUnit,
    [MaxLength(10)] string? AcceptableLimit) : ICommand;
