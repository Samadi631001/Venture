using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Compatibility;

public class EditCompatibilityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(100)]
    public string? CompatibilityDescription { get; set; }
    public int? CompatibilityNumber { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
}
