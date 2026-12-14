using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardPeriod;

public class EditJobHazardPeriodDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [MaxLength(10)]
    public string? StartDate { get; set; }
    [MaxLength(10)]
    public string? EndDate { get; set; }
    public bool? ClosePeriod { get; set; }
    [MaxLength(100)]
    public string? PeriodDescription { get; set; }
    public bool? IsVisible { get; set; }
    public int? JobHazardPeriodId { get; set; }
}
