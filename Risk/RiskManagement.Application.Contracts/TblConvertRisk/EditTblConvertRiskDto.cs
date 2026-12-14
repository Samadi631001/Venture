using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.TblConvertRisk;
public record EditTblConvertRiskDto(
    Guid Guid,
    long Revision,
    [MaxLength(300)] string? Type,
    string? Description,
    [MaxLength(2)] string? Probability,
    [MaxLength(10)] string? Consequence,
    [MaxLength(1000)] string? RiskActions,
    int? RiskHdrFkey,
    string? Comment,
    string? RiskActionsPerior) : ICommand;
