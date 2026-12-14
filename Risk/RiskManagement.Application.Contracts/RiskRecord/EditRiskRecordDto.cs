using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskRecord;

public class EditRiskRecordDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? RiskAssessmentFormId { get; set; }
    [MaxLength(10)]
    public string? Date { get; set; }
    public short? ProcessType { get; set; }
    [MaxLength(200)]
    public string? GroupDescription { get; set; }
    [MaxLength(500)]
    public string? Description { get; set; }
    [MaxLength(200)]
    public string? FirstConsequence { get; set; }
    [MaxLength(200)]
    public string? SecondConsequence { get; set; }
    [MaxLength(200)]
    public string? ThirdConsequence { get; set; }
    public string? Comment { get; set; }
    public short? TimeRisk { get; set; }
    public short? LocationType { get; set; }
    public short? Identity { get; set; }
    public int? InternalRiskTypeId { get; set; }
    public int? RiskTypeId { get; set; }
    public Guid? UnitGuid { get; set; }
}
