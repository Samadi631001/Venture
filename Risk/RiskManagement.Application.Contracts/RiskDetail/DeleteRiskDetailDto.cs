using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskDetail;
public record DeleteRiskDetailDto(
    Guid Guid, long Revision) : ICommand;
