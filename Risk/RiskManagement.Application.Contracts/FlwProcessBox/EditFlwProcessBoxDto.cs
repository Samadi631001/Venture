using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.FlwProcessBox;
public record EditFlwProcessBoxDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Desc1,
    [MaxLength(100)] string? Desc2) : ICommand;
