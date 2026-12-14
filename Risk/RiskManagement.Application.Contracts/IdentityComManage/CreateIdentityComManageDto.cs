using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentityComManage;
public record CreateIdentityComManageDto(
    [Required, MaxLength(1000)] string? Desc,
    [Required] int? IdentityHdrFkey) : ICommand;
