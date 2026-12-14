using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskForm;
public record DeleteRiskFormDto(
    Guid Guid, long Revision) : ICommand;
