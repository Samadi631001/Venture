using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Impact;

public class CreateImpactDto : ICommand
{
    [Required, MaxLength(50)]
    public string? Description { get; set; }
}
