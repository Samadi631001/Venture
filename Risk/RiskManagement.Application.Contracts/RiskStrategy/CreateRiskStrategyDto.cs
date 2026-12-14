using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskStrategy;

public class CreateRiskStrategyDto : ICommand
{
    [MaxLength(4)]
    public string? LatinName { get; set; }
    [Required, MaxLength(70)]
    public string? Title { get; set; }
    public int? QSPMScore { get; set; }
}
