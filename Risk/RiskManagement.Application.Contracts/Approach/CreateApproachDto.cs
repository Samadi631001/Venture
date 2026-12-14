using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Approach;

public class CreateApproachDto : ICommand
{
    [Required, MaxLength(50)]
    public string? Description { get; set; }
    public short? ProcessType { get; set; }
}
