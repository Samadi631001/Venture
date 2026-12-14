using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ImpactScope;

public class CreateImpactScopeDto : ICommand
{
    [Required, MaxLength(50)]
    public string? Title { get; set; }
    public int? Score { get; set; }
    public short? VentureType { get; set; }
}
