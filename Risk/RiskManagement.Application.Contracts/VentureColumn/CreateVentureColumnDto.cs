using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureColumn;

public class CreateVentureColumnDto : ICommand
{
    [Required, MaxLength(100)]
    public string? Title { get; set; }
    public int? FormDefinitionId { get; set; }
}
