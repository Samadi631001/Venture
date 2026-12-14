using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentityComControl;
public record CreateIdentityComControlDto(
    [Required, MaxLength(1000)] string? Desc,
    [Required] int? IdentityHdrFkey) : ICommand;
