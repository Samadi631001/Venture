using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.HazardType;

public class CreateHazardTypeDto : ICommand
{
    [Required, MaxLength(50)]
    public string? Title { get; set; }
}
