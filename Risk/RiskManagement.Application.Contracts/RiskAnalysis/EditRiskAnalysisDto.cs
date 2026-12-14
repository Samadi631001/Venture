using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskAnalysis;

public class EditRiskAnalysisDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [MaxLength(10)]
    public string? Date { get; set; }
    [MaxLength(10)]
    public string? Number { get; set; }
    [Required]
    public int? RiskRecordId { get; set; }
    public int? ConsequenceId { get; set; }
    public int? ProbabilityId { get; set; }
    [MaxLength(100)]
    public string? ApproachIds { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
}
