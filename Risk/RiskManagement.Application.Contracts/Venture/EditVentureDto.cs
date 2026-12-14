using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Venture;

public class EditVentureDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? InternalRiskTypeId { get; set; }
    [MaxLength(10)]
    public string? FormNumber { get; set; }
    public short? VentureType { get; set; }
    [MaxLength(2000)]
    public string? Description { get; set; }
    public int? VentureIdentity { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
    [MaxLength(10)]
    public string? DateWrite { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? ImpactId { get; set; }
    public short? SendType { get; set; }
    public int? PeriodId { get; set; }
    public int? VentureResponseId { get; set; }
    public int? TopReport { get; set; }
    [MaxLength(11)]
    public string? ManageChangeNo { get; set; }
    public Guid? UnitGuid { get; set; }
}
