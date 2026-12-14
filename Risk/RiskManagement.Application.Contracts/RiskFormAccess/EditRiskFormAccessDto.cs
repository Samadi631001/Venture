using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskFormAccess;
public record EditRiskFormAccessDto(
    Guid Guid,
    long Revision,
    [Required] int? RiskFormsFkey) : ICommand;
