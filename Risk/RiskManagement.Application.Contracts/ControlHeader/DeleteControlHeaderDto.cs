using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ControlHeader;
public record DeleteControlHeaderDto(
    Guid Guid, long Revision) : ICommand;
