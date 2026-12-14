using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Impact;
public record EditImpactDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Desc) : ICommand;
