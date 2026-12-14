using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskActions;
public record CreateRiskActionsDto(
    [Required, MaxLength(1000)] string? Desc,
    int? RiskDtlFkey,
    short? State) : ICommand;
