using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ImportLayout;

public class EditImportLayoutDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string? Description { get; set; }
    [MaxLength(10)]
    public string? Separator { get; set; }
    public short? FileType { get; set; }
}
