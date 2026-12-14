using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskTypeInside;
public record EditRiskTypeInsideDto(
    Guid Guid,
    long Revision,
    [MaxLength(50)] string? Desc,
    short? Type,
    [MaxLength(40)] string? RiskGroupName,
    [MaxLength(1000)] string? Comment1,
    [MaxLength(1000)] string? Comment2) : ICommand;
