using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.GradeRisk;
public record CreateGradeRiskDto(
    [Required] int? ProbabilityFkey,
    [Required] int? ForceRiskFkey,
    [Required] int? ConsequenceFkey) : ICommand;
