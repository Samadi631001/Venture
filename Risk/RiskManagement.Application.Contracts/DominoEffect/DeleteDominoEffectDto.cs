using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DominoEffect;

public class DeleteDominoEffectDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
