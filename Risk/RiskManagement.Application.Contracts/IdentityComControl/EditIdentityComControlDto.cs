using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentityComControl;
public record EditIdentityComControlDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(1000)] string? Desc,
    [Required] int? IdentityHdrFkey) : ICommand;
