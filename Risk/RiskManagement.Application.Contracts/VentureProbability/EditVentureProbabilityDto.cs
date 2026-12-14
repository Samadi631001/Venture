using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureProbability;
public record EditVentureProbabilityDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? ProbabilityDesc,
    int? ProbabilityNo,
    int? VentureColumnNameId,
    short? VentureType) : ICommand;
