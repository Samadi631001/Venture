using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskIdentification;

public class EditRiskIdentificationDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? RiskDetailId { get; set; }
    [Required]
    public int? RiskHeaderId { get; set; }
    public short? LocationType { get; set; }
    [MaxLength(1000)]
    public string? Comment { get; set; }
    [MaxLength(50)]
    public string? TimeRisk { get; set; }
    [MaxLength(50)]
    public string? Identity { get; set; }
    [MaxLength(10)]
    public string? Date { get; set; }
    [MaxLength(100)]
    public string? InternalRiskTypeIds { get; set; }
    [MaxLength(100)]
    public string? InternalRiskApproachIds { get; set; }
    public int? InternalRiskTypeId { get; set; }
}
