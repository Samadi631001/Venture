using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ControlDetail;

public class EditControlDetailDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
    public int? ControlHeaderId { get; set; }
    [MaxLength(10)]
    public string? StartDate { get; set; }
    [MaxLength(10)]
    public string? EndDate { get; set; }
    public int? ProjectDetailId { get; set; }
    [Required, MaxLength(300)]
    public string? Description { get; set; }
    [MaxLength(1000)]
    public string? Resources { get; set; }
    public Guid? ExecutorPositionGuid { get; set; }
}
