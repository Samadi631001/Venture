using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAspect;

public class EditEnvironmentalAspectDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(150)]
    public string? Description { get; set; }
    public short ProcessType { get; set; }
}
