using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskControl;

public class CreateRiskControlDto : ICommand
{
    public short? ProcessType { get; set; }
    public string? Comment { get; set; }
    public int? MasterId { get; set; }
    public int? RiskAnalysisId { get; set; }
    public int? RiskRecordId { get; set; }
}
