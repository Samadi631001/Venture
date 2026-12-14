using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Intensity;
public record EditIntensityDto(
    Guid Guid,
    long Revision,
    int? IntensityFactor,
    [MaxLength(20)] string? IntensityTitle,
    [MaxLength(50)] string? IntensityRange,
    int? VentureColumnNameId,
    short? VentureType) : ICommand;
