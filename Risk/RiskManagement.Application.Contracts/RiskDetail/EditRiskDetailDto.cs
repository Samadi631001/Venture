using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskDetail;
public record EditRiskDetailDto(
    Guid Guid,
    long Revision,
    [Required] int? RiskHdrFkey,
    [MaxLength(200)] string? Desc,
    int? RiskTypeFkey,
    int? ConsequenceFkey,
    int? ProbabilityFkey,
    int? FormOuterFkey,
    short? AmelType,
    [MaxLength(100)] string? ApproachListFkey) : ICommand;
