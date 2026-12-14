using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Consequence;

public class EditConsequenceDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string Title { get; set; } = null!;
    [System.Text.Json.Serialization.JsonRequired]
    public int Number { get; set; }
    [MaxLength(50)]
    public string? LatinDesc { get; set; }
    [MaxLength(200)]
    public string? Comment { get; set; }
}
