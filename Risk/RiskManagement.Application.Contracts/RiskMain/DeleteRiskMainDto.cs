using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskMain;
public record DeleteRiskMainDto(
    Guid Guid, long Revision) : ICommand;
