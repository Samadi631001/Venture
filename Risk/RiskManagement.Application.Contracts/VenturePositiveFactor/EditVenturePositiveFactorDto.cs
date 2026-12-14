using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VenturePositiveFactor;

public class EditVenturePositiveFactorDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
    public int? VentureId { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }
    public short? VenturePtype { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
    public int? PositiveRiskTypeInsideId { get; set; }
}
