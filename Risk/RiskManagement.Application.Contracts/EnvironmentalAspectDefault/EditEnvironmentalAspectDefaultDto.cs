using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAspectDefault;

public class EditEnvironmentalAspectDefaultDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public double? Value { get; set; }
    [MaxLength(4)]
    public string? StartDate { get; set; }
    [MaxLength(4)]
    public string? EndDate { get; set; }
    [MaxLength(100)]
    public string? Series { get; set; }
}
