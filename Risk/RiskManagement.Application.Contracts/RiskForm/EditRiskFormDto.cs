using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskForm;
public record EditRiskFormDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? Name) : ICommand;
