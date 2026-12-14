using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskFormAccess;
public record CreateRiskFormAccessDto(
    [Required] int? RiskFormsFkey) : ICommand;
