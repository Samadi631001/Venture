using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentityHeader;
public record DeleteIdentityHeaderDto(
    Guid Guid, long Revision) : ICommand;
