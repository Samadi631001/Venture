using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Approach;
public record EditApproachDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Desc,
    short? PType) : ICommand;
