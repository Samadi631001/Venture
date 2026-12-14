using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ImpactScope;

public class EditImpactScopeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string? Title { get; set; }
    public int? Score { get; set; }
    public short? VentureType { get; set; }
}
