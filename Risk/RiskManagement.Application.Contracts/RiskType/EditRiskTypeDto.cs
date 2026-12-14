using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskType;

public class EditRiskTypeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(300)]
    public string Title { get; set; } = null!;
    public Guid UnitGuid { get; set; }
}
