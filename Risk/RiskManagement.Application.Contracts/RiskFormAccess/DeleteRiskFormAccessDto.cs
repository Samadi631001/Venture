using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskFormAccess;
public record DeleteRiskFormAccessDto(
    Guid Guid, long Revision) : ICommand;
