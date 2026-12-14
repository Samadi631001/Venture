using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazard;

public class EditJobHazardDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
    [MaxLength(500)]
    public string? Title { get; set; }
    public int? HazardTypeId { get; set; }
    public int? FormNumber { get; set; }
    [MaxLength(10)]
    public string? FormDate { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? ProcessStepId { get; set; }
    public short? NormalType { get; set; }
    public short? SendType { get; set; }
    public int? JobHazardPeriodId { get; set; }
    public Guid? UnitGuid { get; set; }
}
