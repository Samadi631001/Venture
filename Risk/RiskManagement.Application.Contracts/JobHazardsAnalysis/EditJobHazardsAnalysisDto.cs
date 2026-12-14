using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardsAnalysis;
public record EditJobHazardsAnalysisDto(
    Guid Guid,
    long Revision,
    [Required] int? JobHazardsHdrId,
    int? TblProbabilityId,
    int? IntensityId,
    [MaxLength(10)] string? CreationDate,
    int? JobHazardsPeriodId,
    short? TypeSend) : ICommand;
