using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskActions;
public record DeleteRiskActionsDto(
    Guid Guid, long Revision) : ICommand;
