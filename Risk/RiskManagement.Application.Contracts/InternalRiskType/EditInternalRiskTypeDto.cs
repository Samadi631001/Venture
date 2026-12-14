using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.InternalRiskType;

public class EditInternalRiskTypeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [MaxLength(50)]
    public string? Description { get; set; }
    public short? Type { get; set; }
    [MaxLength(40)]
    public string? RiskGroupName { get; set; }
    [MaxLength(1000)]
    public string? Comment1 { get; set; }
    [MaxLength(1000)]
    public string? Comment2 { get; set; }
}
