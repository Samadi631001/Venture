using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DominoEffect;

public class EditDominoEffectDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(100)]
    public string? Title { get; set; }
    public int? Score { get; set; }
    public short? VentureType { get; set; }
}
