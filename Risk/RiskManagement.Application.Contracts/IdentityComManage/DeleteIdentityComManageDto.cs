using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentityComManage;
public record DeleteIdentityComManageDto(
    Guid Guid, long Revision) : ICommand;
