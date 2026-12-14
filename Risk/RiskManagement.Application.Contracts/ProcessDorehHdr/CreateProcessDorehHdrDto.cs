using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ProcessDorehHdr;
public record CreateProcessDorehHdrDto(
    [Required, MaxLength(100)] string? Desc,
    int? TblFormsFkey) : ICommand;
