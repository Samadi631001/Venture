using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskControl;
public record DeleteRiskControlDto(
    Guid Guid, long Revision) : ICommand;
