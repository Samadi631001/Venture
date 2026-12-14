using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Duration;

public class EditDurationDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(100)]
    public string? DurationDescription { get; set; }
    public int? DurationNumber { get; set; }
    public short? VentureType { get; set; }
}
