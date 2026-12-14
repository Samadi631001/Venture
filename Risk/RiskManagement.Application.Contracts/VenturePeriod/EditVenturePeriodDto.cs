using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VenturePeriod;
public record EditVenturePeriodDto(
    Guid Guid,
    long Revision,
    [MaxLength(10)] string? StartDate,
    [MaxLength(10)] string? EndDate,
    bool? ClosePeriod,
    [MaxLength(100)] string? PeriodDesc,
    bool? IsDisplay,
    int? Fkey) : ICommand;
