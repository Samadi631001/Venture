using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Venture;
public record DeleteVentureDto(
    Guid Guid, long Revision) : ICommand;
