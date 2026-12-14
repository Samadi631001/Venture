using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskAnalysis;
public record EditRiskAnalysisDto(
    Guid Guid,
    long Revision,
    [MaxLength(10)] string? Date,
    [MaxLength(10)] string? No,
    [Required] int? RiskMainFkey,
    int? ConsequenceFkey,
    int? ProbabilityFkey,
    [MaxLength(100)] string? ApproachListFkey,
    int? FlwProcessBoxFkey,
    int? ProcessDorehHdrFkey) : ICommand;
