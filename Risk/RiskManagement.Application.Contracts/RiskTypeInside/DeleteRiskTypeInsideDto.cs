using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskTypeInside;
public record DeleteRiskTypeInsideDto(
    Guid Guid, long Revision) : ICommand;
