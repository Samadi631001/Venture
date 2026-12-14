using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskMain;
public record EditRiskMainDto(
    Guid Guid,
    long Revision,
    int? RiskFormsFkey,
    [MaxLength(10)] string? Date,
    short? PType,
    [MaxLength(200)] string? GroupDesc,
    [MaxLength(500)] string? Desc,
    [MaxLength(200)] string? Payamad1,
    [MaxLength(200)] string? Payamad2,
    [MaxLength(200)] string? Payamad3,
    string? Comment,
    short? TimeRisk,
    short? LocationType,
    short? Identity,
    int? RiskTypeInsideFkey,
    int? RiskTypeFkey,
    Guid? UnitGuid) : ICommand;
