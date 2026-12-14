using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskConversion;

public class EditRiskConversionDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [MaxLength(300)]
    public string? Type { get; set; }
    public string? Description { get; set; }
    [MaxLength(2)]
    public string? Probability { get; set; }
    [MaxLength(10)]
    public string? Consequence { get; set; }
    [MaxLength(1000)]
    public string? MitigationActions { get; set; }
    public int? RiskHeaderId { get; set; }
    public string? Comment { get; set; }
    public string? PriorMitigationActions { get; set; }
}
