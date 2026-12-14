using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardsHeader;
public record EditJobHazardsHeaderDto(
    Guid Guid,
    long Revision,
    [MaxLength(10)] string? CreationDate,
    [MaxLength(500)] string? Title,
    int? HazarsTypeId,
    int? FormNumber,
    [MaxLength(10)] string? FormDate,
    int? ProcessDorehHdrId,
    int? FlwProcBoxId,
    short? NormalType,
    short? TypeSend,
    int? JobHazardsPeriodId,
    Guid? UnitGuid) : ICommand;
