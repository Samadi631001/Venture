using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentityComControl;
public record DeleteIdentityComControlDto(
    Guid Guid, long Revision) : ICommand;
