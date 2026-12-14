using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardFactor;

public class EditJobHazardFactorDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(1000)]
    public string? Title { get; set; }
    [Required]
    public int? JobHazardId { get; set; }
    public short? Model { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
}
