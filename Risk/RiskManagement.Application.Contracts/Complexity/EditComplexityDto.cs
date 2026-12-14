using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Complexity;

public class EditComplexityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(100)]
    public string? ComplexityDescription { get; set; }
    public int? ComplexityNumber { get; set; }
}
