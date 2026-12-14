using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Venture;
public record EditVentureDto(
    Guid Guid,
    long Revision,
    int? RiskTypeInsideFkey,
    [MaxLength(10)] string? FormNumber,
    short? Vtype,
    [MaxLength(2000)] string? Descript,
    int? VentureIdentity,
    [MaxLength(10)] string? CreationDate,
    [MaxLength(10)] string? DateWrite,
    int? FlwProcessBoxFkey,
    int? ProcessDorehHdrFkey,
    int? ImpactFkey,
    short? TypeSend,
    int? PeriodFkey,
    int? VentureResponseFkey,
    int? TopReport,
    [MaxLength(11)] string? ManageChangeNo,
    Guid? UnitGuid) : ICommand;
