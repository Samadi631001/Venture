using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Impact;
public record CreateImpactDto(
    [Required, MaxLength(50)] string? Desc) : ICommand;
