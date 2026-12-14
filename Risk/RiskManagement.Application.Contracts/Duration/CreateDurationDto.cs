using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Duration;

public class CreateDurationDto : ICommand
{
    [Required, MaxLength(100)]
    public string? DurationDescription { get; set; }
    public int? DurationNumber { get; set; }
    public short? VentureType { get; set; }
}
