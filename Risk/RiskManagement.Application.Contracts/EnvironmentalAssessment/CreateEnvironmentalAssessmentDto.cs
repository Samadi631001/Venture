using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAssessment;

public class CreateEnvironmentalAssessmentDto : ICommand
{
    [MaxLength(10)]
    public string? Date { get; set; }
    public int? Year { get; set; }
    public int? ProcessLevelId { get; set; }
    public short ProcessType { get; set; }
    public short? SendType { get; set; }
    [MaxLength(10)]
    public string? FormNumber { get; set; }
    public Guid? UnitGuid { get; set; }
}
