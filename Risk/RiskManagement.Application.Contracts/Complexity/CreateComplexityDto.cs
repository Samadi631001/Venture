using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Complexity;

public class CreateComplexityDto : ICommand
{
    [Required, MaxLength(100)]
    public string? ComplexityDescription { get; set; }
    public int? ComplexityNumber { get; set; }
}
