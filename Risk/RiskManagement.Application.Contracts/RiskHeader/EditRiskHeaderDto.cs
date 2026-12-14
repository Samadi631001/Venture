using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskHeader;

public class EditRiskHeaderDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [MaxLength(10)]
    public string? Date { get; set; }
    public int? Number { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? RiskAssessmentFormId { get; set; }
    public int? ExternalFormHeaderId { get; set; }
    [Required]
    public Guid? UnitGuid { get; set; }
}
