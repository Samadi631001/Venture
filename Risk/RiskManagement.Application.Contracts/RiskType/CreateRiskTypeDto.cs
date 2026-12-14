using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskType;

public class CreateRiskTypeDto : ICommand
{
    [Required, MaxLength(300)]
    public string Title { get; set; } = null!;
    public Guid UnitGuid { get; set; }
}
