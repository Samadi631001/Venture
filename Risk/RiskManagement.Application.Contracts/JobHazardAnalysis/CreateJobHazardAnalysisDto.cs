using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardAnalysis;

public class CreateJobHazardAnalysisDto : ICommand
{
    [Required]
    public int? JobHazardId { get; set; }
    public int? VentureProbabilityId { get; set; }
    public int? IntensityId { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
    public int? JobHazardPeriodId { get; set; }
    public short? SendType { get; set; }
}
