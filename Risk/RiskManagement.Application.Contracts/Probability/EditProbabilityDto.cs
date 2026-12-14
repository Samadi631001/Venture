using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Probability;

public class EditProbabilityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string Title { get; set; } = null!;
    [Required, StringLength(1, MinimumLength = 1)]
    public string Abbreviation { get; set; } = null!;
    [MaxLength(50)]
    public string? LatinDesc { get; set; }
    [MaxLength(200)]
    public string? Comment { get; set; }
}
