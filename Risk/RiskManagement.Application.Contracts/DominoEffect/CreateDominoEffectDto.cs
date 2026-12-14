using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DominoEffect;

public class CreateDominoEffectDto : ICommand
{
    [Required, MaxLength(100)]
    public string? Title { get; set; }
    public int? Score { get; set; }
    public short? VentureType { get; set; }
}
