using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentityHeader;
public record EditIdentityHeaderDto(
    Guid Guid,
    long Revision,
    int? RiskDtlFkey,
    [Required] int? RiskHdrFkey,
    short? LocationType,
    [MaxLength(1000)] string? Comment,
    [MaxLength(50)] string? TimeRisk,
    [MaxLength(50)] string? Identity,
    [MaxLength(10)] string? Date,
    [MaxLength(100)] string? RiskTypeInsideListFkey,
    [MaxLength(100)] string? RiskTypeInsideListRoykardFkey,
    int? RiskTypeInsideFkey) : ICommand;
