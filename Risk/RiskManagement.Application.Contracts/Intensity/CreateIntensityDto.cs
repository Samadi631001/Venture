using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Intensity;

public class CreateIntensityDto : ICommand
{
    public int? IntensityFactor { get; set; }
    [MaxLength(20)]
    public string? IntensityTitle { get; set; }
    [MaxLength(50)]
    public string? IntensityRange { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
}
