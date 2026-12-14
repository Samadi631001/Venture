using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskActions;
public record EditRiskActionsDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(1000)] string? Desc,
    int? RiskDtlFkey,
    short? State) : ICommand;
