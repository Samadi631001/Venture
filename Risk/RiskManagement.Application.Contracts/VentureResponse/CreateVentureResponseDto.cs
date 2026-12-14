using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponse;

public class CreateVentureResponseDto : ICommand
{
    [Required, MaxLength(50)]
    public string? ResponseDescription { get; set; }
    public short? ResponseType { get; set; }
}
