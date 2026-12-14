using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskDetail;

public class CreateRiskDetailDto : ICommand
{
    [Required]
    public int? RiskHeaderId { get; set; }
    [MaxLength(200)]
    public string? Description { get; set; }
    public int? RiskTypeId { get; set; }
    public int? ConsequenceId { get; set; }
    public int? ProbabilityId { get; set; }
    public int? ExternalFormId { get; set; }
    public short? AmelType { get; set; }
    [MaxLength(100)]
    public string? ApproachIds { get; set; }
}
