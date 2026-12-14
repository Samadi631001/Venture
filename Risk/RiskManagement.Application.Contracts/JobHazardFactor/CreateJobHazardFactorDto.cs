using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardFactor;

public class CreateJobHazardFactorDto : ICommand
{
    [Required, MaxLength(1000)]
    public string? Title { get; set; }
    [Required]
    public int? JobHazardId { get; set; }
    public short? Model { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
}
