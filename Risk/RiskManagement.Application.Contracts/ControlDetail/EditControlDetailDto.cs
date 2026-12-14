using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ControlDetail;
public record EditControlDetailDto(
    Guid Guid,
    long Revision,
    [Required] int? ControlHdrFkey,
    [MaxLength(10)] string? StartDate,
    [MaxLength(10)] string? EndDate,
    int? ProjectDtlFkey,
    [Required, MaxLength(300)] string? Desc,
    [MaxLength(1000)] string? Manabe,
    Guid? ExecutorPositionGuid) : ICommand;
